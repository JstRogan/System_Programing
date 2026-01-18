using System.Net;
using System.Net.Sockets;
using System.Text;

static string EvaluateBoard(string[,] board)
{
    // Check Rows
    for (int i = 0; i < 3; i++)
    {
        if (!string.IsNullOrEmpty(board[i, 0]) && board[i, 0] == board[i, 1] && board[i, 0] == board[i, 2])
            return $"{i}0{i}1{i}2"; // Coordinates of winning line
    }
    
    // Check Cols
    for (int i = 0; i < 3; i++)
    {
        if (!string.IsNullOrEmpty(board[0, i]) && board[0, i] == board[1, i] && board[0, i] == board[2, i])
            return $"0{i}1{i}2{i}";
    }
    
    // Diagonals
    if (!string.IsNullOrEmpty(board[0, 0]) && board[0, 0] == board[1, 1] && board[0, 0] == board[2, 2])
        return "001122";
        
    if (!string.IsNullOrEmpty(board[0, 2]) && board[0, 2] == board[1, 1] && board[0, 2] == board[2, 0])
        return "021120";
    
    // Check Draw
    bool isFull = true;
    foreach (var cell in board)
    {
        if (string.IsNullOrEmpty(cell) || cell == " ")
        {
            isFull = false;
            break;
        }
    }

    return isFull ? "Draw" : "";
}

TcpListener server = new(IPAddress.Any, 3003);
server.Start();
Console.WriteLine("TicTacToe Server Online. Awaiting players...");

TcpClient p1 = await server.AcceptTcpClientAsync();
Console.WriteLine("Player 1 Joined.");

TcpClient p2 = await server.AcceptTcpClientAsync();
Console.WriteLine("Player 2 Joined.");

ManualResetEvent turnP1 = new(false);
ManualResetEvent turnP2 = new(false);

string[,] gameBoard = new string[3, 3];
string gameStatus = "";

Task HandlePlayer(TcpClient player, ManualResetEvent myTurn, ManualResetEvent nextTurn)
{
    return Task.Run(async () =>
    {
        using NetworkStream ns = player.GetStream();
        using var reader = new StreamReader(ns, Encoding.UTF8);
        using var writer = new StreamWriter(ns, Encoding.UTF8) { AutoFlush = true };

        while (true)
        {
            myTurn.WaitOne();

            // Send Board State
            StringBuilder sb = new StringBuilder();
            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    sb.Append(gameBoard[r, c] ?? " ");
                }
            }
            await writer.WriteLineAsync(sb.ToString());
            
            // Check Status
            gameStatus = EvaluateBoard(gameBoard);
            await writer.WriteLineAsync(gameStatus);

            // Read Input
            string? coordsPayload = await reader.ReadLineAsync(); // "x y"
            string? symbol = await reader.ReadLineAsync();

            if (!string.IsNullOrEmpty(coordsPayload))
            {
                // Parse "x y" from client (client sends "cursorX cursorY" -> we map to array [y, x] or [x,y])
                // Original used: game[Convert.ToInt32(message[2]), Convert.ToInt32(message[0])]
                // message is "x y" (index 0 is x, index 2 is y).
                // Array access was game[y, x] (rows, cols).
                
                // Let's parse safely
                var parts = coordsPayload.Split(' ');
                int x = int.Parse(parts[0]);
                int y = int.Parse(parts[1]);
                
                // Original code mapped x->col, y->row? or vice versa.
                // Original: game[Convert.ToInt32(Convert.ToString(message[2])), Convert.ToInt32(Convert.ToString(message[0]))]
                // message[0] is first digit (x), message[2] is third digit (y).
                // game[y, x]
                
                gameBoard[y, x] = symbol;
            }

            myTurn.Reset();
            nextTurn.Set();
            
            if(gameStatus.Length >= 4) break; // Win or Draw
        }
    });
}

// Start Game Loop
Task t1 = HandlePlayer(p1, turnP1, turnP2);
Task t2 = HandlePlayer(p2, turnP2, turnP1);

turnP1.Set(); // Player 1 starts

await Task.WhenAll(t1, t2);
Console.WriteLine("Game Over.");


