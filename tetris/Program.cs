using System;

namespace ConsoleTetris
{
    class Program
    {
        // ── CONSTANTES ──────────────────────────────────────
        const int ROWS = 20, COLS = 10;

        // ── TABULEIRO ───────────────────────────────────────
        static int[,] board = new int[ROWS, COLS];

        // ── PEÇAS (7 peças × 4×4) ───────────────────────────
        static int[,,] shapes = {
            {{0,0,0,0},{1,1,1,1},{0,0,0,0},{0,0,0,0}}, // I
            {{0,0,0,0},{0,1,1,0},{0,1,1,0},{0,0,0,0}}, // O
            {{0,0,0,0},{0,1,0,0},{1,1,1,0},{0,0,0,0}}, // T
            {{0,0,0,0},{0,1,1,0},{1,1,0,0},{0,0,0,0}}, // S
            {{0,0,0,0},{1,1,0,0},{0,1,1,0},{0,0,0,0}}, // Z
            {{0,0,0,0},{1,0,0,0},{1,1,1,0},{0,0,0,0}}, // J
            {{0,0,0,0},{0,0,1,0},{1,1,1,0},{0,0,0,0}}  // L
        };

        static char[] colors = { ' ', 'I', 'O', 'T', 'S', 'Z', 'J', 'L' };

        // ── ESTADO DO JOGO ──────────────────────────────────
        static int[,] curShape;
        static int curPiece, posX, posY, score, level, lines;
        static bool gameOver;
        static Random rng = new Random();

        // ── ENTRY POINT ─────────────────────────────────────
        static void Main()
        {
            Console.CursorVisible = false;
            Console.SetWindowSize(30, 24);
            Spawn();
            Run();
            Console.WriteLine($"\nGame Over! Score: {score}");
        }

        static void Run()
        {
            long lastFall = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            while (!gameOver)
            {
                if (Console.KeyAvailable)
                {
                    var k = Console.ReadKey(true).Key;
                    if (k == ConsoleKey.LeftArrow)  Move(-1, 0);
                    if (k == ConsoleKey.RightArrow) Move(1, 0);
                    if (k == ConsoleKey.DownArrow)  Move(0, 1);
                    if (k == ConsoleKey.UpArrow)    Rotate();
                    if (k == ConsoleKey.Escape)    gameOver = true;
                }

                long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                int interval = Math.Max(100, 500 - level * 40);
                if (now - lastFall >= interval) { Move(0, 1); lastFall = now; }

                Draw();
                System.Threading.Thread.Sleep(16);
            }
        }

        static void Move(int dx, int dy)
        {
            if (Valid(curShape, posX + dx, posY + dy)) { posX += dx; posY += dy; }
            else if (dy == 1) { Lock(); Spawn(); }
        }

        static void Rotate()
        {
            int[,] r = new int[4,4];
            for (int row=0; row<4; row++)
                for (int col=0; col<4; col++)
                    r[col, 3-row] = curShape[row, col];
            if (Valid(r, posX, posY)) curShape = r;
        }

        static bool Valid(int[,] s, int x, int y)
        {
            for (int r=0; r<4; r++)
                for (int c=0; c<4; c++)
                {
                    if (s[r,c] == 0) continue;
                    int br = y+r, bc = x+c;
                    if (bc < 0 || bc >= COLS) return false;
                    if (br >= ROWS) return false;
                    if (br >= 0 && board[br,bc] != 0) return false;
                }
            return true;
        }

        static void Lock()
        {
            for (int r=0; r<4; r++)
                for (int c=0; c<4; c++)
                    if (curShape[r,c]!=0 && posY+r >= 0)
                        board[posY+r, posX+c] = curPiece + 1;
            ClearLines();
        }

        static void ClearLines()
        {
            int[] pts = {0,100,300,500,800};
            int cleared = 0;
            for (int r = ROWS-1; r >= 0; r--)
            {
                bool full = true;
                for (int c=0; c<COLS; c++) if(board[r,c]==0){full=false;break;}
                if (!full) continue;
                for (int row=r; row>0; row--)
                    for (int c=0; c<COLS; c++)
                        board[row,c] = board[row-1,c];
                for (int c=0; c<COLS; c++) board[0,c]=0;
                cleared++; r++;
            }
            lines += cleared;
            score += pts[Math.Min(cleared,4)] * (level+1);
            level = lines / 10;
        }

        static void Spawn()
        {
            curPiece = rng.Next(7);
            curShape = new int[4,4];
            for(int r=0;r<4;r++)
                for(int c=0;c<4;c++)
                    curShape[r,c] = shapes[curPiece,r,c];
            posX = 3; posY = -1;
            if (!Valid(curShape, posX, posY+1)) gameOver = true;
        }

        static void Draw()
        {
            Console.SetCursorPosition(0, 0);
            Console.Write($"Score: {score,-6} Level: {level+1,-3} Lines: {lines}\n");
            Console.Write("┌" + new string('─', COLS*2) + "┐\n");

            for (int r=0; r<ROWS; r++)
            {
                Console.Write("│");
                for (int c=0; c<COLS; c++)
                {
                    // Verifica se há peça ativa nesta célula
                    bool isActive = false;
                    int pr = r - posY, pc = c - posX;
                    if (pr>=0&&pr<4&&pc>=0&&pc<4&&curShape[pr,pc]!=0)
                        isActive = true;

                    if (isActive) Console.Write("[]");
                    else if (board[r,c] != 0) Console.Write("██");
                    else Console.Write("  ");
                }
                Console.Write("│\n");
            }
            Console.Write("└" + new string('─', COLS*2) + "┘\n");
        }
    }
}