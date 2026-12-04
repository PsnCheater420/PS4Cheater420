using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

// ps4debug-NG client (wire protocol v1.3, capability 1.1)
// Written against PROTOCOL.md of github.com/Pharaoh2k/ps4debug-NG
class PS4Debug
{
    const uint MAGIC = 0xFFAABBCC;
    const uint SUCCESS = 0x80000000;

    const uint CMD_VERSION = 0xBD000001;
    const uint CMD_FW_VERSION = 0xBD000500;
    const uint CMD_BRANDING = 0xBD000501;
    const uint CMD_PROC_LIST = 0xBDAA0001;
    const uint CMD_PROC_READ = 0xBDAA0002;
    const uint CMD_PROC_WRITE = 0xBDAA0003;
    const uint CMD_PROC_MAPS = 0xBDAA0004;
    const uint CMD_PROC_INFO = 0xBDAA000A;
    const uint CMD_PROC_ALLOC = 0xBDAA000B;
    const uint CMD_PROC_FREE = 0xBDAA000C;
    const uint CMD_KERN_BASE = 0xBDCC0001;
    const uint CMD_CONSOLE_NOTIFY = 0xBDDD0004;
    const uint CMD_FOREGROUND = 0xBDDD0006;

    TcpClient tcp; NetworkStream ns;

    public void Connect(string ip)
    {
        tcp = new TcpClient { NoDelay = true };
        var r = tcp.BeginConnect(ip, 744, null, null);
        if (!r.AsyncWaitHandle.WaitOne(5000)) throw new Exception("Connection timed out. Is ps4debug-NG loaded?");
        tcp.EndConnect(r);
        ns = tcp.GetStream();
        ns.ReadTimeout = 15000;
    }

    void Send(uint cmd, byte[] body)
    {
        int len = body == null ? 0 : body.Length;
        byte[] p = new byte[12 + len];
        BitConverter.GetBytes(MAGIC).CopyTo(p, 0);
        BitConverter.GetBytes(cmd).CopyTo(p, 4);
        BitConverter.GetBytes((uint)len).CopyTo(p, 8);
        if (len > 0) body.CopyTo(p, 12);
        ns.Write(p, 0, p.Length);
    }

    byte[] Recv(int n)
    {
        byte[] b = new byte[n]; int got = 0;
        while (got < n)
        {
            int r = ns.Read(b, got, n - got);
            if (r <= 0) throw new Exception("Connection closed by PS4.");
            got += r;
        }
        return b;
    }

    void Check()
    {
        uint s = BitConverter.ToUInt32(Recv(4), 0);
        if (s != SUCCESS) throw new Exception("PS4 returned status 0x" + s.ToString("X8"));
    }

    static string Str(byte[] b, int off, int max)
    {
        int end = off; while (end < off + max && b[end] != 0) end++;
        return Encoding.UTF8.GetString(b, off, end - off);
    }

    // ---- Info commands: NO status word, data only ----
    public string Version()
    {
        Send(CMD_VERSION, null);
        int len = BitConverter.ToInt32(Recv(4), 0);
        return Encoding.ASCII.GetString(Recv(len));
    }

    public string Firmware()
    {
        Send(CMD_FW_VERSION, null);
        ushort v = BitConverter.ToUInt16(Recv(2), 0);
        // The README says decimal (1402 = 14.02), PROTOCOL.md says BCD (0x1402). Handle both.
        bool bcd = v == 0x505 || v == 0x507 || v >= 0x600;
        string fw = bcd
            ? ((v >> 8) & 0xFF).ToString("X") + "." + (v & 0xFF).ToString("X2")
            : (v / 100) + "." + (v % 100).ToString("00");
        return fw + " (raw 0x" + v.ToString("X") + ")";
    }

    public string Branding()
    {
        Send(CMD_BRANDING, null);
        int len = BitConverter.ToInt32(Recv(4), 0);
        byte[] d = Recv(len);
        int nul = Array.IndexOf(d, (byte)0);
        if (nul < 0) return Encoding.ASCII.GetString(d);
        return Encoding.ASCII.GetString(d, 0, nul) + "  (capability " + Encoding.ASCII.GetString(d, nul + 1, d.Length - nul - 1) + ")";
    }

    // ---- Process commands: status word first ----
    public void ListProcesses()
    {
        Send(CMD_PROC_LIST, null); Check();
        int n = BitConverter.ToInt32(Recv(4), 0);
        byte[] d = Recv(n * 36);
        for (int i = 0; i < n; i++)
            Console.WriteLine("{0,6}  {1}", BitConverter.ToInt32(d, i * 36 + 32), Str(d, i * 36, 32));
    }

    public void ProcInfo(int pid)
    {
        Send(CMD_PROC_INFO, BitConverter.GetBytes(pid)); Check();
        byte[] d = Recv(188);
        Console.WriteLine("pid:       " + BitConverter.ToUInt32(d, 0));
        Console.WriteLine("name:      " + Str(d, 4, 40));
        Console.WriteLine("path:      " + Str(d, 44, 64));
        Console.WriteLine("titleid:   " + Str(d, 108, 16));
        Console.WriteLine("contentid: " + Str(d, 124, 64));
    }

    public void Maps(int pid)
    {
        Send(CMD_PROC_MAPS, BitConverter.GetBytes(pid)); Check();
        int n = BitConverter.ToInt32(Recv(4), 0);
        byte[] d = Recv(n * 64);
        Console.WriteLine("{0,-18} {1,-18} {2,-5} {3}", "start", "end", "prot", "name");
        for (int i = 0; i < n; i++)
        {
            int o = i * 64;
            ulong s = BitConverter.ToUInt64(d, o), e = BitConverter.ToUInt64(d, o + 8);
            ulong prot = BitConverter.ToUInt64(d, o + 24);
            string p = ((prot & 1) != 0 ? "r" : "-") + ((prot & 2) != 0 ? "w" : "-") + ((prot & 4) != 0 ? "x" : "-");
            Console.WriteLine("0x{0:X16} 0x{1:X16} {2,-5} {3}", s, e, p, Str(d, o + 32, 32));
        }
    }

    static byte[] Hdr(int pid, ulong addr, int len)
    {
        byte[] h = new byte[16];
        BitConverter.GetBytes(pid).CopyTo(h, 0);
        BitConverter.GetBytes(addr).CopyTo(h, 4);
        BitConverter.GetBytes(len).CopyTo(h, 12);
        return h;
    }

    public byte[] Read(int pid, ulong addr, int len)
    {
        Send(CMD_PROC_READ, Hdr(pid, addr, len)); Check();
        return Recv(len);
    }

    // Server verifies by readback; success means bytes really landed.
    public void Write(int pid, ulong addr, byte[] data)
    {
        Send(CMD_PROC_WRITE, Hdr(pid, addr, data.Length)); Check();
        ns.Write(data, 0, data.Length);
        Check();
    }

    public ulong Alloc(int pid, int len)
    {
        byte[] b = new byte[8];
        BitConverter.GetBytes(pid).CopyTo(b, 0);
        BitConverter.GetBytes(len).CopyTo(b, 4);
        Send(CMD_PROC_ALLOC, b); Check();
        return BitConverter.ToUInt64(Recv(8), 0);
    }

    public void Free(int pid, ulong addr, int len)
    {
        Send(CMD_PROC_FREE, Hdr(pid, addr, len)); Check();
    }

    public void ForegroundApp()
    {
        Send(CMD_FOREGROUND, null); Check();
        byte[] d = Recv(132);
        uint pid = BitConverter.ToUInt32(d, 0);
        if (pid == 0) { Console.WriteLine("No foreground game."); return; }
        Console.WriteLine("pid:       " + pid);
        Console.WriteLine("titleid:   " + Str(d, 4, 16));
        Console.WriteLine("contentid: " + Str(d, 20, 64));
        Console.WriteLine("name:      " + Str(d, 84, 40));
        Console.WriteLine("version:   " + Str(d, 124, 8));
    }

    public ulong KernBase()
    {
        Send(CMD_KERN_BASE, null); Check();
        return BitConverter.ToUInt64(Recv(8), 0);
    }

    public void Notify(string text)
    {
        byte[] t = Encoding.UTF8.GetBytes(text + "\0");
        byte[] b = new byte[8 + t.Length];
        BitConverter.GetBytes(222).CopyTo(b, 0);
        BitConverter.GetBytes(t.Length).CopyTo(b, 4);
        t.CopyTo(b, 8);
        Send(CMD_CONSOLE_NOTIFY, b); Check();
    }

    // ---- UDP discovery on port 1010 ----
    public static string Discover()
    {
        using (var u = new UdpClient())
        {
            u.EnableBroadcast = true;
            u.Client.ReceiveTimeout = 3000;
            byte[] magic = BitConverter.GetBytes(0xFFFFAAAA);
            u.Send(magic, 4, new IPEndPoint(IPAddress.Broadcast, 1010));
            var from = new IPEndPoint(IPAddress.Any, 0);
            try { byte[] r = u.Receive(ref from); if (r.Length == 4 && BitConverter.ToUInt32(r, 0) == 0xFFFFAAAA) return from.Address.ToString(); }
            catch (SocketException) { }
        }
        return null;
    }

    static byte[] Hex(string s)
    {
        s = s.Replace(" ", "");
        if (s.Length % 2 != 0) throw new Exception("Hex string must have an even number of digits.");
        byte[] b = new byte[s.Length / 2];
        for (int i = 0; i < b.Length; i++) b[i] = Convert.ToByte(s.Substring(i * 2, 2), 16);
        return b;
    }

    static ulong Addr(string s) { return Convert.ToUInt64(s.StartsWith("0x") ? s.Substring(2) : s, 16); }

    static void Help()
    {
        Console.WriteLine("Commands:");
        Console.WriteLine("  info                          version, firmware, branding");
        Console.WriteLine("  list                          running processes");
        Console.WriteLine("  fg                            foreground game (pid, titleid, version)");
        Console.WriteLine("  pinfo <pid>                   process details");
        Console.WriteLine("  maps  <pid>                   memory map");
        Console.WriteLine("  read  <pid> <addr> <len>      dump memory (hex)");
        Console.WriteLine("  write <pid> <addr> <hex>      write bytes (verified by the PS4)");
        Console.WriteLine("  alloc <pid> <len>             allocate memory in process");
        Console.WriteLine("  free  <pid> <addr> <len>      free memory");
        Console.WriteLine("  kbase                         kernel base address");
        Console.WriteLine("  notify <text>                 show a notification on the PS4");
        Console.WriteLine("  quit");
    }

    static void Main(string[] args)
    {
        Console.Title = "PS4Debug-NG Connect";

        // Payload loader mode:  PS4DebugConnect.exe send <ip> <file.bin> [port]
        if (args.Length >= 3 && args[0].ToLower() == "send")
        {
            int port = args.Length > 3 ? int.Parse(args[3]) : 9090;
            try
            {
                byte[] bin = System.IO.File.ReadAllBytes(args[2]);
                using (var s = new TcpClient())
                {
                    s.Connect(args[1], port);
                    var st = s.GetStream();
                    st.Write(bin, 0, bin.Length);
                }
                Console.WriteLine("Sent " + bin.Length + " bytes to " + args[1] + ":" + port + ". Wait for the notification on the PS4.");
            }
            catch (Exception e) { Console.WriteLine("Send failed: " + e.Message); }
            return;
        }

        string ip = args.Length > 0 ? args[0] : null;
        if (ip == null)
        {
            Console.WriteLine("Searching for PS4 on the network...");
            ip = Discover();
            if (ip != null) Console.WriteLine("Found PS4 at " + ip);
            else { Console.Write("Not found. Enter PS4 IP: "); ip = Console.ReadLine().Trim(); }
        }

        var c = new PS4Debug();
        try
        {
            c.Connect(ip);
            Console.WriteLine("Connected to " + ip);
            Console.WriteLine("Protocol:  " + c.Version());
            Console.WriteLine("Firmware:  " + c.Firmware());
            Console.WriteLine("Payload:   " + c.Branding());
            try { c.Notify("PS4Cheater420 Has Been Loaded"); } catch { /* notification is cosmetic, don't fail the connection over it */ }
        }
        catch (Exception e)
        {
            Console.WriteLine("Failed: " + e.Message);
            Console.WriteLine("Make sure GoldHEN is running and ps4debug-NG is loaded (it should show a notification).");
            Console.WriteLine("Press any key to exit.");
            Console.ReadKey(); return;
        }

        Help();
        while (true)
        {
            Console.Write("> ");
            string line = Console.ReadLine();
            if (line == null) break;
            string[] a = line.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (a.Length == 0) continue;
            try
            {
                switch (a[0].ToLower())
                {
                    case "info": Console.WriteLine(c.Version() + " | FW " + c.Firmware() + " | " + c.Branding()); break;
                    case "list": c.ListProcesses(); break;
                    case "fg": c.ForegroundApp(); break;
                    case "pinfo": c.ProcInfo(int.Parse(a[1])); break;
                    case "maps": c.Maps(int.Parse(a[1])); break;
                    case "read":
                        Console.WriteLine(BitConverter.ToString(c.Read(int.Parse(a[1]), Addr(a[2]), int.Parse(a[3]))).Replace("-", " "));
                        break;
                    case "write":
                        c.Write(int.Parse(a[1]), Addr(a[2]), Hex(string.Join("", a, 3, a.Length - 3)));
                        Console.WriteLine("Written and verified.");
                        break;
                    case "alloc": Console.WriteLine("0x" + c.Alloc(int.Parse(a[1]), int.Parse(a[2])).ToString("X")); break;
                    case "free": c.Free(int.Parse(a[1]), Addr(a[2]), int.Parse(a[3])); Console.WriteLine("Freed."); break;
                    case "kbase": Console.WriteLine("0x" + c.KernBase().ToString("X")); break;
                    case "notify": c.Notify(string.Join(" ", a, 1, a.Length - 1)); break;
                    case "quit": case "exit": return;
                    default: Help(); break;
                }
            }
            catch (IndexOutOfRangeException) { Console.WriteLine("Missing argument. Type help."); }
            catch (Exception e) { Console.WriteLine("Error: " + e.Message); }
        }
    }
}
