using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

[assembly: System.Reflection.AssemblyProduct("ToN Midnight Counter")]
[assembly: System.Reflection.AssemblyVersion("1.0.1.0")]
[assembly: System.Reflection.AssemblyFileVersion("1.0.1.0")]

class Midnight : Form {
    int wins;
    bool active, likelyWin;
    DateTime started, lastDeath;
    string path, pending = "";
    StreamReader reader;
    readonly string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), @"AppData\LocalLow\VRChat\VRChat");
    string status = "WAITING";

    void Parse(string msg, DateTime time) {
        if (msg == "[Behaviour] OnMasterClientSwitched" || msg.StartsWith("[Behaviour] Joining or Creating Room")) {
            wins = 0;
            active = false;
        } else if (msg.StartsWith("This round is taking place at ")) {
            active = true;
            likelyWin = false;
            started = time;
            lastDeath = DateTime.MinValue;
            if (msg.EndsWith("round type is Midnight", StringComparison.OrdinalIgnoreCase) ||
                msg.EndsWith("round type is ミッドナイト")) { wins = 0; }
        } else if (active && msg.StartsWith("[DEATH][")) {
            lastDeath = time;
        } else if (active && msg == "RoundOver") {
            // shortcut: late deaths can mimic a wipe, prefer a survivor event if ToN adds one.
            // Short wipes in death runs can end five seconds after the last notification.
            int window = (time-started).TotalSeconds < 60 ? 5 : 1;
            likelyWin = (time-lastDeath).TotalSeconds > window;
        } else if (active && (msg == "Round was valid." || msg.StartsWith("Player Won,"))) {
            if (msg == "Round was valid." && !likelyWin) return;
            wins = Math.Min(15, wins + 1);
            active = false;
        } else if (active && (msg.StartsWith("Player lost,") || msg == "Verified Round End")) {
            active = false;
        }
    }
    void Poll() {
        try {
            var latest = new DirectoryInfo(folder).GetFiles("output_log_*.txt").OrderByDescending(x => x.Name).FirstOrDefault();
            if (latest == null) { status = "WAITING"; return; }
            if (path != latest.FullName || latest.Length < reader.BaseStream.Position) {
                var next = new StreamReader(new FileStream(latest.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete), Encoding.UTF8);
                if (reader != null) reader.Dispose();
                reader = next;
                path = latest.FullName;
                pending = "";
                wins = 0;
                active = false;
            }
            string data = pending + reader.ReadToEnd();
            int start = 0, end;
            while ((end = data.IndexOf('\n', start)) >= 0) {
                int sep = data.IndexOf(" -  ", start, end-start, StringComparison.Ordinal);
                DateTime time;
                if (sep >= start + 19 && sep < start + 40 && DateTime.TryParseExact(
                    data.Substring(start,19), "yyyy.MM.dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out time))
                    Parse(data.Substring(sep+4, end-sep-4).Trim(), time);
                start = end+1;
            }
            pending = data.Substring(start);
            status = wins == 15 ? "READY" : "MIDNIGHT";
        } catch (DirectoryNotFoundException) { status = "WAITING"; }
          catch (IOException) { status = "LOG ERROR"; path = null; }
          catch (UnauthorizedAccessException) { status = "LOG ERROR"; }
        finally { Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e) {
        var g = e.Graphics;
        var color = wins == 15 ? Color.Aquamarine : Color.FromArgb(179,161,255);
        using (var brush = new SolidBrush(color))
        using (var font = new Font("Segoe UI", 9, FontStyle.Bold))
        using (var number = new Font("Segoe UI", 22, FontStyle.Bold)) {
            g.DrawString(status == "MIDNIGHT" ? "MIDNIGHT ~" : status == "READY" ? "READY ~" : status,font,brush,10,15);
            g.DrawString(status == "READY" || status == "MIDNIGHT" ? wins+"/15" : "--/15",number,Brushes.White,101,1);
            for (int i=0;i<15;i++) g.FillRectangle(i<wins ? brush : Brushes.DarkSlateGray, 12+i*12,46,10,4);
        }
    }

    [STAThread] static void Main(string[] args) {
        Application.EnableVisualStyles();
        var app = new Midnight();
        if (args.Length > 0 && args[0] == "--test") {
            string round = "This round is taking place at Hotel (28) and the round type is ";
            DateTime t = DateTime.Today;
            Action<string> send = msg => app.Parse(msg,t);
            string won = "Player Won, not killer";
            for(int i=1;i<=16;i++){
                send(round+"Classic"); send(won); send(won);
                if(app.wins!=Math.Min(i,15)) throw new Exception("count");
            }
            foreach(string reset in new[]{round+"Midnight",round+"ミッドナイト","[Behaviour] OnMasterClientSwitched"}){
                send(reset);
                if(app.wins!=0) throw new Exception("reset");
                send(round+"Classic"); send(won);
                send(round+"Classic"); send("[DEATH][last]"); t=t.AddSeconds(1); send("RoundOver");
                send("Round was valid."); send("Player lost, not killer");
                if(app.wins!=1) throw new Exception("loss");
            }
            send(round+"Classic"); send("[DEATH][me]"); t=t.AddSeconds(8);
            send("RoundOver"); send("Round was valid."); send("Player lost, not killer");
            if(app.wins!=2) throw new Exception("other survivor");
            send(round+"Classic"); send("[DEATH][other]"); send("RoundOver");
            send("Round was valid."); send(won);
            if(app.wins!=3) throw new Exception("late death");
            foreach(int duration in new[]{29,60}) {
                send(round+"Classic"); t=t.AddSeconds(duration-5); send("[DEATH][last]");
                t=t.AddSeconds(5); send("RoundOver"); send("Round was valid."); send("Player lost, not killer");
                if(app.wins!=(duration==29?3:4)) throw new Exception("death run");
            }
            app.Poll();
            Console.WriteLine("PASS "+app.status+" "+app.wins+"/15");
            return;
        }
        app.Text = "ToN Midnight";
        app.FormBorderStyle = FormBorderStyle.None;
        app.ClientSize = new Size(202,61);
        app.StartPosition = FormStartPosition.Manual;
        app.Location = new Point(Screen.PrimaryScreen.WorkingArea.Right-226,32);
        app.TopMost = true;
        app.DoubleBuffered = true;
        app.BackColor = Color.FromArgb(19,20,35);
        app.Opacity = 0.94;
        var menu = new ContextMenuStrip();
        menu.Items.Add("終了",null,delegate { app.Close(); });
        app.ContextMenuStrip = menu;
        Point offset = Point.Empty;
        app.MouseDown += (s,e) => offset = e.Location;
        app.MouseMove += (s,e) => { if(e.Button == MouseButtons.Left) app.Location = Point.Subtract(Cursor.Position,new Size(offset)); };
        var timer = new Timer { Interval = 1000 };
        timer.Tick += delegate { app.Poll(); };
        app.Poll();
        timer.Start();
        Application.Run(app);
    }
}
