using UnityEngine;

namespace CozyInteractions
{
    public class ArcadeTetrisGame : MonoBehaviour
    {
        [SerializeField] private ArcadeInput arcadeInput;
        [SerializeField] private MeshRenderer screenRenderer;
        [SerializeField] private int width = 10;
        [SerializeField] private int height = 20;
        [SerializeField] private float fallInterval = 0.75f;
        [SerializeField] private float softDropMultiplier = 0.12f;

        private readonly Color32 emptyColor = new Color32(20, 20, 22, 255);
        private readonly Color32 ghostColor = new Color32(35, 35, 40, 255);
        private readonly Color32[] pieceColors =
        {
            new Color32(95, 205, 228, 255),
            new Color32(255, 241, 118, 255),
            new Color32(255, 121, 198, 255),
            new Color32(189, 147, 249, 255),
            new Color32(139, 233, 253, 255),
            new Color32(80, 250, 123, 255),
            new Color32(255, 85, 85, 255),
        };

        private int[,] board;
        private Texture2D screenTexture;
        private float fallTimer;
        private bool running;

        private Tetromino active;
        private Vector2Int activePosition;

        private static readonly Vector2Int[][] Shapes =
        {
            new[] { new Vector2Int(-2, 0), new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(1, 0) },
            new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(0, 1), new Vector2Int(1, 1) },
            new[] { new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(0, 1) },
            new[] { new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(1, 1) },
            new[] { new Vector2Int(-1, 1), new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(1, 0) },
            new[] { new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(0, 1), new Vector2Int(1, 1) },
            new[] { new Vector2Int(-1, 1), new Vector2Int(0, 1), new Vector2Int(0, 0), new Vector2Int(1, 0) },
        };

        private void Awake()
        {
            board = new int[width, height];
            EnsureScreenTexture();
            DrawBoard();
        }

        private void Update()
        {
            if (!running || arcadeInput == null)
            {
                return;
            }

            HandleInput();

            float currentInterval = arcadeInput.IsDownHeld() ? fallInterval * softDropMultiplier : fallInterval;
            fallTimer += Time.deltaTime;
            if (fallTimer >= currentInterval)
            {
                fallTimer = 0f;
                StepDown();
            }
        }

        public void StartSession()
        {
            board = new int[width, height];
            SpawnPiece();
            running = true;
            fallTimer = 0f;
            DrawBoard();
        }

        public void StopSession()
        {
            running = false;
            DrawBoard();
        }

        private void HandleInput()
        {
            if (arcadeInput.ConsumeLeft())
            {
                TryMove(new Vector2Int(-1, 0));
            }

            if (arcadeInput.ConsumeRight())
            {
                TryMove(new Vector2Int(1, 0));
            }

            if (arcadeInput.ConsumeRotate())
            {
                TryRotate();
            }

            if (arcadeInput.ConsumeDownPress())
            {
                StepDown();
            }

            if (arcadeInput.ConsumeAction())
            {
                HardDrop();
            }
        }

        private void StepDown()
        {
            if (CanPlace(active, activePosition + Vector2Int.down))
            {
                activePosition += Vector2Int.down;
                DrawBoard();
                return;
            }

            PlaceActiveOnBoard();
            ClearLines();
            SpawnPiece();
            DrawBoard();
        }

        private void HardDrop()
        {
            while (CanPlace(active, activePosition + Vector2Int.down))
            {
                activePosition += Vector2Int.down;
            }

            StepDown();
        }

        private void SpawnPiece()
        {
            int shapeIndex = Random.Range(0, Shapes.Length);
            active = new Tetromino(Shapes[shapeIndex], shapeIndex + 1);
            activePosition = new Vector2Int(width / 2, height - 2);

            if (!CanPlace(active, activePosition))
            {
                StartSession();
            }
        }

        private void TryMove(Vector2Int delta)
        {
            Vector2Int target = activePosition + delta;
            if (CanPlace(active, target))
            {
                activePosition = target;
                DrawBoard();
            }
        }

        private void TryRotate()
        {
            Tetromino rotated = active.GetRotated();
            if (CanPlace(rotated, activePosition))
            {
                active = rotated;
                DrawBoard();
                return;
            }

            if (CanPlace(rotated, activePosition + Vector2Int.left))
            {
                active = rotated;
                activePosition += Vector2Int.left;
                DrawBoard();
                return;
            }

            if (CanPlace(rotated, activePosition + Vector2Int.right))
            {
                active = rotated;
                activePosition += Vector2Int.right;
                DrawBoard();
            }
        }

        private bool CanPlace(Tetromino piece, Vector2Int position)
        {
            for (int i = 0; i < piece.Cells.Length; i++)
            {
                Vector2Int boardPos = piece.Cells[i] + position;
                if (boardPos.x < 0 || boardPos.x >= width || boardPos.y < 0)
                {
                    return false;
                }

                if (boardPos.y < height && board[boardPos.x, boardPos.y] != 0)
                {
                    return false;
                }
            }

            return true;
        }

        private void PlaceActiveOnBoard()
        {
            for (int i = 0; i < active.Cells.Length; i++)
            {
                Vector2Int pos = active.Cells[i] + activePosition;
                if (pos.x >= 0 && pos.x < width && pos.y >= 0 && pos.y < height)
                {
                    board[pos.x, pos.y] = active.ColorIndex;
                }
            }
        }

        private void ClearLines()
        {
            for (int y = 0; y < height; y++)
            {
                bool full = true;
                for (int x = 0; x < width; x++)
                {
                    if (board[x, y] == 0)
                    {
                        full = false;
                        break;
                    }
                }

                if (!full)
                {
                    continue;
                }

                for (int clearY = y; clearY < height - 1; clearY++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        board[x, clearY] = board[x, clearY + 1];
                    }
                }

                for (int x = 0; x < width; x++)
                {
                    board[x, height - 1] = 0;
                }

                y--;
            }
        }

        private void EnsureScreenTexture()
        {
            if (screenTexture != null)
            {
                return;
            }

            screenTexture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            screenTexture.filterMode = FilterMode.Point;
            screenTexture.wrapMode = TextureWrapMode.Clamp;

            if (screenRenderer != null)
            {
                Material runtimeMaterial = new Material(screenRenderer.sharedMaterial);
                screenRenderer.material = runtimeMaterial;

                if (runtimeMaterial.HasProperty("_BaseMap"))
                {
                    runtimeMaterial.SetTexture("_BaseMap", screenTexture);
                }
                else if (runtimeMaterial.HasProperty("_MainTex"))
                {
                    runtimeMaterial.SetTexture("_MainTex", screenTexture);
                }
            }
        }

        private void DrawBoard()
        {
            EnsureScreenTexture();
            if (screenTexture == null)
            {
                return;
            }

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int value = board[x, y];
                    Color32 color = value == 0 ? emptyColor : pieceColors[value - 1];
                    screenTexture.SetPixel(x, y, color);
                }
            }

            if (running)
            {
                DrawGhost();
                DrawPiece(active, activePosition, pieceColors[active.ColorIndex - 1]);
            }

            screenTexture.Apply();
        }

        private void DrawGhost()
        {
            Vector2Int ghostPos = activePosition;
            while (CanPlace(active, ghostPos + Vector2Int.down))
            {
                ghostPos += Vector2Int.down;
            }

            DrawPiece(active, ghostPos, ghostColor);
        }

        private void DrawPiece(Tetromino piece, Vector2Int position, Color32 color)
        {
            for (int i = 0; i < piece.Cells.Length; i++)
            {
                Vector2Int cell = piece.Cells[i] + position;
                if (cell.x >= 0 && cell.x < width && cell.y >= 0 && cell.y < height)
                {
                    screenTexture.SetPixel(cell.x, cell.y, color);
                }
            }
        }

        private struct Tetromino
        {
            public Tetromino(Vector2Int[] cells, int colorIndex)
            {
                Cells = new Vector2Int[cells.Length];
                for (int i = 0; i < cells.Length; i++)
                {
                    Cells[i] = cells[i];
                }

                ColorIndex = colorIndex;
            }

            public Vector2Int[] Cells { get; }
            public int ColorIndex { get; }

            public Tetromino GetRotated()
            {
                Vector2Int[] rotated = new Vector2Int[Cells.Length];
                for (int i = 0; i < Cells.Length; i++)
                {
                    rotated[i] = new Vector2Int(-Cells[i].y, Cells[i].x);
                }

                return new Tetromino(rotated, ColorIndex);
            }
        }
    }
}
