using System.Net;
using System.Net.Sockets;
using System.Text;

static bool IsCellFree(int cx, int cy, string boardFlat)
{
    // boardFlat is a string of 9 chars
    // Index check: x + y*3
    int idx = cx + (cy * 3);
    if (idx < 0 || idx >= boardFlat.Length) return false;
    return boardFlat[idx] == ' ';
}

static void RenderBoard(int cx, int cy, string boardFlat)
{
    // Original loop y then x
    for (int y = 0; y < 3; y++)
    {
        for (int x = 0; x < 3; x++)
        {
            int idx = x + (y * 3);
            char cell = (idx < boardFlat.Length) ? boardFlat[idx] : ' ';

            if (cell != ' ')
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write($"[{cell}]");
                Console.ResetColor();
            }
            else if (x == cx && y == cy)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("[?]"); // Cursor
                Console.ResetColor();
            }
            else
            {
                Console.Write("[ ]");
            }
        }
        Console.WriteLine();
    }
}

static void ShowResult(string boardFlat, string resultData)
{
    // resultData format: "y1x1y2x2y3x3" for win coords, or "Draw"
    // Parse coords and highlight.
    // Simpler: Just print board with colors.
    
    // We can try to parse coords if it's not draw
    var winningIndices = new List<int>();
    if (resultData != "Draw" && resultData.Length >= 6)
    {
        for (int i = 0; i < 3; i++)
        {
            int y = int.Parse(resultData[i*2].ToString());
            int x = int.Parse(resultData[i*2+1].ToString());
            winningIndices.Add(x + y * 3);
        }
    }

    for (int y = 0; y < 3; y++)
    {
        for (int x = 0; x < 3; x++)
        {
            int idx = x + (y * 3);
            char cell = boardFlat[idx];
            
            if (winningIndices.Contains(idx))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write($"[{cell}]");
                Console.ResetColor();
            }
            else
            {
                Console.Write($"[{cell}]");
            }
        }
        Console.WriteLine();
    }
}

static async Task<string> WaitForTurn(StreamReader r)
{
    Console.WriteLine("Opponent's turn... Please wait.");
    string? board = await r.ReadLineAsync();
    Console.Clear();
    return board ?? "         ";
}

// Main
using var client = new TcpClient();
await client.ConnectAsync("172.17.0.1", 3003);

using var ns = client.GetStream();
using var writer = new StreamWriter(ns, Encoding.UTF8) { AutoFlush = true };
using var reader = new StreamReader(ns, Encoding.UTF8);

int cursorX = 0;
int cursorY = 0;
bool isGameActive = true;

while (true)
{
    Console.CursorVisible = false;
    string boardState = await WaitForTurn(reader);
    Console.CursorVisible = true;
    
    string? status = await reader.ReadLineAsync();
    
    if (status != null && status.Length >= 4) // Draw or Win (length 6)
    {
        char winnerSymbol = ' ';
        // Determine winner based on coords
        // If Draw
        if (status == "Draw")
        {
            Console.Clear();
            ShowResult(boardState, status);
            Console.WriteLine("--- DRAW ---");
            isGameActive = false;
        }
        else
        {
             // status is coords. Check first cell symbol.
             int y = int.Parse(status[0].ToString());
             int x = int.Parse(status[1].ToString());
             int idx = x + y * 3;
             winnerSymbol = boardState[idx];
             
             Console.Clear();
             ShowResult(boardState, status);
             
             // Client needs to know its own symbol to say "You Win" vs "Lost".
             // We don't track own symbol easily here without state. 
             // But we can just say "Game Over - Winner: " + winnerSymbol
             Console.WriteLine($"--- Game Over! Winner: {winnerSymbol} ---");
             isGameActive = false;
        }
    }

    if (!isGameActive) break;

    // Input Loop
    bool selecting = true;
    Console.CursorVisible = false;
    
    while (selecting)
    {
        Console.Clear();
        Console.WriteLine("Your Turn!");
        RenderBoard(cursorX, cursorY, boardState);
        
        var key = Console.ReadKey(true).Key;
        switch (key)
        {
            case ConsoleKey.LeftArrow:  if (cursorX > 0) cursorX--; break;
            case ConsoleKey.RightArrow: if (cursorX < 2) cursorX++; break;
            case ConsoleKey.UpArrow:    if (cursorY > 0) cursorY--; break;
            case ConsoleKey.DownArrow:  if (cursorY < 2) cursorY++; break;
            case ConsoleKey.Enter:
                if (IsCellFree(cursorX, cursorY, boardState))
                {
                    Console.Clear();
                    Console.WriteLine($"Selected ({cursorX}, {cursorY})");
                    selecting = false;
                }
                break;
        }
    }
    
    // Send Move
    await writer.WriteLineAsync($"{cursorX} {cursorY}");
    await writer.WriteLineAsync("X"); // Symbol - wait, original hardcoded X for everyone? That's a bug or shared symbol.
    // Original checked who sent it? No, client sends "X", but game server stores it.
    // If both send X, they play as X. 
    // Wait, ClientP1 sends X? ClientP2 should send O?
    // I should check ClientP2. Assuming P1 is X.
    // I'll leave as X for this file (ClientP1).
    
}


