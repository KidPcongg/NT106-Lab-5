using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Bai5.Models;

namespace Bai5.Backend
{
    public class RestApiServer : IDisposable
    {
        private HttpListener _listener;
        private CancellationTokenSource _cts;
        private readonly string _dataFilePath;
        private readonly string _emailImagesDir;
        private readonly object _dbLock = new object();
        private ApiDatabaseModel _db;
        private const string SecretKey = "NT106_Lab04_Secret_Key_For_Jwt_Authentication_UIT!";

        public int Port { get; private set; }
        public bool IsRunning => _listener != null && _listener.IsListening;
        public bool IsLanEnabled { get; private set; }
        public string LanFallbackReason { get; private set; }

        public event Action<string, string, int, string> RequestLogged;

        public RestApiServer(int port = 5000, string customDataPath = null)
        {
            Port = port;
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            _dataFilePath = customDataPath ?? Path.Combine(baseDir, "Data", "food_api_db.json");
            _emailImagesDir = Path.Combine(Path.GetDirectoryName(_dataFilePath) ?? baseDir, "EmailImages");
            LoadOrCreateDatabase();
        }

        private void LoadOrCreateDatabase()
        {
            lock (_dbLock)
            {
                try
                {
                    string dir = Path.GetDirectoryName(_dataFilePath);
                    if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                        Directory.CreateDirectory(dir);

                    if (File.Exists(_dataFilePath))
                    {
                        string json = File.ReadAllText(_dataFilePath, Encoding.UTF8);
                        _db = JsonSerializer.Deserialize<ApiDatabaseModel>(json) ?? new ApiDatabaseModel();
                    }
                }
                catch
                {
                    _db = null;
                }

                if (_db == null || _db.Dishes == null || _db.Dishes.Count == 0)
                {
                    _db = CreateSeedData();
                    SaveDatabaseInternal();
                }
            }
        }

        private ApiDatabaseModel CreateSeedData()
        {
            var seed = new ApiDatabaseModel();

            seed.Users.Add(new User
            {
                Username = "baonv",
                PasswordHash = HashPassword("123456"),
                Email = "baonv@uit.edu.vn",
                FirstName = "Bảo",
                LastName = "Nguyễn Văn",
                Phone = "0901234567",
                Birthday = "2003-04-20",
                Language = "vi",
                Sex = "Male"
            });

            seed.Users.Add(new User
            {
                Username = "phatpt",
                PasswordHash = HashPassword("123456"),
                Email = "phatpt@uit.edu.vn",
                FirstName = "Phát",
                LastName = "Phan Trung",
                Phone = "0912345678",
                Birthday = "2002-10-15",
                Language = "vi",
                Sex = "Male"
            });

            seed.Dishes.AddRange(new List<Dish>
            {
                new Dish
                {
                    Id = 1,
                    TenMonAn = "Bún Bò Huế",
                    Gia = 35000,
                    DiaChi = "123 - ABC - DEF",
                    HinhAnh = "https://images.unsplash.com/photo-1582878826629-29b7ad1cdc43?w=500&auto=format&fit=crop&q=60",
                    MoTa = "Bún bò Huế cay nồng thơm ngon với chả cua và nạm bò.",
                    NguoiDongGop = "baonv",
                    NgayTao = DateTime.Now.AddDays(-5)
                },
                new Dish
                {
                    Id = 2,
                    TenMonAn = "Phở",
                    Gia = 40000,
                    DiaChi = "345 - ABC - DEF",
                    HinhAnh = "https://images.unsplash.com/photo-1594998893017-36147cbcae05?w=500&auto=format&fit=crop&q=60",
                    MoTa = "Phở bò truyền thống nước dùng hầm xương ngọt thanh đậm đà.",
                    NguoiDongGop = "baonv",
                    NgayTao = DateTime.Now.AddDays(-4)
                },
                new Dish
                {
                    Id = 3,
                    TenMonAn = "Cơm tấm",
                    Gia = 40000,
                    DiaChi = "Cơm tấm - ABC - DEF",
                    HinhAnh = "https://images.unsplash.com/photo-1626082927389-6cd097cdc6ec?w=500&auto=format&fit=crop&q=60",
                    MoTa = "Cơm tấm sườn bì chả nướng than thơm lừng ăn kèm nước mắm chua ngọt.",
                    NguoiDongGop = "phatpt",
                    NgayTao = DateTime.Now.AddDays(-3)
                },
                new Dish
                {
                    Id = 4,
                    TenMonAn = "Hủ tiếu",
                    Gia = 30000,
                    DiaChi = "Hủ tiếu - ABC - DEF",
                    HinhAnh = "https://images.unsplash.com/photo-1569718212165-3a8278d5f624?w=500&auto=format&fit=crop&q=60",
                    MoTa = "Hủ tiếu Nam Vang tôm thịt thơm ngon nóng hổi.",
                    NguoiDongGop = "baonv",
                    NgayTao = DateTime.Now.AddDays(-2)
                },
                new Dish
                {
                    Id = 5,
                    TenMonAn = "Bún chả",
                    Gia = 45000,
                    DiaChi = "Bún chả - ABC - DEF",
                    HinhAnh = "https://images.unsplash.com/photo-1559847844-5315695dadae?w=500&auto=format&fit=crop&q=60",
                    MoTa = "Bún chả Hà Nội nướng than hoa ăn cùng nem rán giòn rụm.",
                    NguoiDongGop = "baonv",
                    NgayTao = DateTime.Now.AddDays(-1)
                },
                new Dish
                {
                    Id = 6,
                    TenMonAn = "Mì Quảng",
                    Gia = 35000,
                    DiaChi = "456 Lê Duẩn, Đà Nẵng",
                    HinhAnh = "https://images.unsplash.com/photo-1617093727343-374698b1b08d?w=500&auto=format&fit=crop&q=60",
                    MoTa = "Mì Quảng tôm thịt đậu phộng bánh tráng giòn.",
                    NguoiDongGop = "phatpt",
                    NgayTao = DateTime.Now
                },
                new Dish
                {
                    Id = 7,
                    TenMonAn = "Bánh xèo miền Tây",
                    Gia = 30000,
                    DiaChi = "78 Nguyễn Trãi, Q.5",
                    HinhAnh = "https://images.unsplash.com/photo-1604382354936-07c5d9983bd3?w=500&auto=format&fit=crop&q=60",
                    MoTa = "Bánh xèo giòn rụm nhân tôm thịt giá đỗ.",
                    NguoiDongGop = "baonv",
                    NgayTao = DateTime.Now
                }
            });

            return seed;
        }

        private void SaveDatabaseInternal()
        {
            try
            {
                string json = JsonSerializer.Serialize(_db, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_dataFilePath, json, Encoding.UTF8);
            }
            catch { }
        }

        private static readonly string[] VirtualAdapterKeywords =
        {
            "vethernet", "hyper-v", "virtual", "wsl", "vmware", "virtualbox",
            "docker", "loopback", "pseudo", "tap", "vpn"
        };

        private static bool IsVirtualAdapter(NetworkInterface ni)
        {
            string combined = $"{ni.Name} {ni.Description}";
            return VirtualAdapterKeywords.Any(k => combined.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        public static List<string> GetLocalLanIPv4Addresses()
        {
            var primaryWifiOrEth = new List<string>();
            var primaryOther = new List<string>();
            var secondaryIps = new List<string>();
            var virtualIps = new List<string>();

            try
            {
                foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus != OperationalStatus.Up ||
                        ni.NetworkInterfaceType == NetworkInterfaceType.Loopback ||
                        ni.NetworkInterfaceType == NetworkInterfaceType.Tunnel)
                    {
                        continue;
                    }

                    bool isVirtual = IsVirtualAdapter(ni);
                    var props = ni.GetIPProperties();
                    bool hasIpv4Gateway = props.GatewayAddresses.Any(g =>
                        g.Address != null &&
                        g.Address.AddressFamily == AddressFamily.InterNetwork &&
                        !IPAddress.Any.Equals(g.Address));

                    bool isWifiOrEthernet =
                        ni.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 ||
                        ni.NetworkInterfaceType == NetworkInterfaceType.Ethernet;

                    foreach (var unicast in props.UnicastAddresses)
                    {
                        if (unicast.Address.AddressFamily != AddressFamily.InterNetwork)
                            continue;

                        string ip = unicast.Address.ToString();
                        if (IPAddress.IsLoopback(unicast.Address) || ip.StartsWith("169.254.", StringComparison.Ordinal))
                            continue;

                        if (isVirtual)
                        {
                            virtualIps.Add(ip);
                        }
                        else if (hasIpv4Gateway)
                        {
                            if (isWifiOrEthernet)
                                primaryWifiOrEth.Add(ip);
                            else
                                primaryOther.Add(ip);
                        }
                        else
                        {
                            secondaryIps.Add(ip);
                        }
                    }
                }
            }
            catch { }

            var physical = primaryWifiOrEth
                .Concat(primaryOther)
                .Concat(secondaryIps)
                .Distinct()
                .ToList();

            return physical.Count > 0 ? physical : virtualIps.Distinct().ToList();
        }

        public void Start()
        {
            if (IsRunning) return;

            _cts = new CancellationTokenSource();
            _listener = new HttpListener();
            _listener.Prefixes.Add($"http://+:{Port}/");

            try
            {
                _listener.Start();
                IsLanEnabled = true;
                LanFallbackReason = null;
                _ = Task.Run(() => ListenLoop(_cts.Token));
                return;
            }
            catch (HttpListenerException ex)
            {
                try { _listener.Close(); } catch { }
                _listener = new HttpListener();
                _listener.Prefixes.Add($"http://localhost:{Port}/");
                _listener.Prefixes.Add($"http://127.0.0.1:{Port}/");

                try
                {
                    _listener.Start();
                    IsLanEnabled = false;
                    LanFallbackReason = ex.Message;
                    _ = Task.Run(() => ListenLoop(_cts.Token));
                    return;
                }
                catch (Exception fallbackEx)
                {
                    try { _listener.Close(); } catch { }
                    _listener = null;
                    _cts.Dispose();
                    _cts = null;
                    IsLanEnabled = false;
                    LanFallbackReason = null;
                    throw new InvalidOperationException($"Không thể khởi động Web API Server trên cổng {Port}: {fallbackEx.Message}", fallbackEx);
                }
            }
            catch (Exception ex)
            {
                try { _listener.Close(); } catch { }
                _listener = null;
                _cts.Dispose();
                _cts = null;
                IsLanEnabled = false;
                LanFallbackReason = null;
                throw new InvalidOperationException($"Không thể khởi động Web API Server trên cổng {Port}: {ex.Message}", ex);
            }
        }

        public void Stop()
        {
            IsLanEnabled = false;
            LanFallbackReason = null;

            if (_cts != null)
            {
                _cts.Cancel();
                _cts = null;
            }

            if (_listener != null)
            {
                try { _listener.Stop(); } catch { }
                try { _listener.Close(); } catch { }
                _listener = null;
            }
        }

        private async Task ListenLoop(CancellationToken token)
        {
            while (!token.IsCancellationRequested && _listener != null && _listener.IsListening)
            {
                try
                {
                    var context = await _listener.GetContextAsync();
                    _ = Task.Run(() => HandleRequest(context));
                }
                catch (HttpListenerException) { break; }
                catch (ObjectDisposedException) { break; }
                catch { }
            }
        }

        private async Task HandleRequest(HttpListenerContext ctx)
        {
            var req = ctx.Request;
            var res = ctx.Response;

            // CORS headers
            res.AddHeader("Access-Control-Allow-Origin", "*");
            res.AddHeader("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE, OPTIONS");
            res.AddHeader("Access-Control-Allow-Headers", "Content-Type, Authorization, Accept");

            string method = req.HttpMethod.ToUpperInvariant();
            string path = req.Url.AbsolutePath.TrimEnd('/');
            string clientIp = req.RemoteEndPoint?.ToString() ?? "unknown";

            int statusCode = 200;

            try
            {
                if (method == "OPTIONS")
                {
                    res.StatusCode = 200;
                    res.Close();
                    RequestLogged?.Invoke("OPTIONS", path, 200, clientIp);
                    return;
                }

                // 1. POST /auth/token (Đăng nhập)
                if (method == "POST" && (path.Equals("/auth/token", StringComparison.OrdinalIgnoreCase) || path.Equals("/api/v1/user/login", StringComparison.OrdinalIgnoreCase)))
                {
                    statusCode = await HandleLoginAsync(req, res);
                }
                // 2. POST /api/v1/user/signup (Đăng ký)
                else if (method == "POST" && path.Equals("/api/v1/user/signup", StringComparison.OrdinalIgnoreCase))
                {
                    statusCode = await HandleSignUpAsync(req, res);
                }
                // 3. GET /api/v1/user/me (Lấy thông tin người dùng hiện tại)
                else if (method == "GET" && path.Equals("/api/v1/user/me", StringComparison.OrdinalIgnoreCase))
                {
                    statusCode = await HandleGetMeAsync(req, res);
                }
                // 4. GET /api/v1/mon-an/all (Tất cả món ăn)
                else if (method == "GET" && (path.Equals("/api/v1/mon-an/all", StringComparison.OrdinalIgnoreCase) || path.Equals("/api/v1/mon-an", StringComparison.OrdinalIgnoreCase)))
                {
                    statusCode = await HandleGetDishesAllAsync(req, res);
                }
                // 5. GET /api/v1/mon-an/my-dishes (Món ăn do tôi đóng góp)
                else if (method == "GET" && path.Equals("/api/v1/mon-an/my-dishes", StringComparison.OrdinalIgnoreCase))
                {
                    statusCode = await HandleGetMyDishesAsync(req, res);
                }
                // 6. POST /api/v1/mon-an/add (Thêm món ăn)
                else if (method == "POST" && (path.Equals("/api/v1/mon-an/add", StringComparison.OrdinalIgnoreCase) || path.Equals("/api/v1/mon-an", StringComparison.OrdinalIgnoreCase)))
                {
                    statusCode = await HandleAddDishAsync(req, res);
                }
                // 6b. POST /api/v1/mon-an/sync-email (Tải món ăn đóng góp qua IMAP)
                else if (method == "POST" && path.Equals("/api/v1/mon-an/sync-email", StringComparison.OrdinalIgnoreCase))
                {
                    statusCode = await HandleSyncEmailAsync(req, res);
                }
                // 6c. POST /api/v1/mon-an/send-email (Gửi email đóng góp món ăn qua SMTP)
                else if (method == "POST" && path.Equals("/api/v1/mon-an/send-email", StringComparison.OrdinalIgnoreCase))
                {
                    statusCode = await HandleSendContributionEmailAsync(req, res);
                }
                // 6d. GET /api/v1/images/{fileName} (Phục vụ ảnh đính kèm từ email đóng góp)
                else if (method == "GET" && path.StartsWith("/api/v1/images/", StringComparison.OrdinalIgnoreCase))
                {
                    string fileName = path.Substring("/api/v1/images/".Length);
                    statusCode = await HandleGetEmailImageAsync(res, fileName);
                }
                // 7. DELETE /api/v1/mon-an/{id} (Xóa món ăn)
                else if (method == "DELETE" && path.StartsWith("/api/v1/mon-an/", StringComparison.OrdinalIgnoreCase))
                {
                    string idStr = path.Substring("/api/v1/mon-an/".Length);
                    if (int.TryParse(idStr, out int dishId))
                    {
                        statusCode = await HandleDeleteDishAsync(req, res, dishId);
                    }
                    else
                    {
                        statusCode = await WriteJsonAsync(res, 400, new { detail = "ID món ăn không hợp lệ." });
                    }
                }
                // 8. GET / or GET /docs (Root status)
                else if (method == "GET" && (path == "" || path == "/docs"))
                {
                    var info = new
                    {
                        server = "NT106 Food REST API Server",
                        version = "5.0",
                        status = "Running",
                        endpoints = new[]
                        {
                            "POST /auth/token",
                            "POST /api/v1/user/signup",
                            "GET /api/v1/user/me",
                            "GET /api/v1/mon-an/all?page=1&pageSize=5",
                            "GET /api/v1/mon-an/my-dishes?page=1&pageSize=5",
                            "POST /api/v1/mon-an/add",
                            "POST /api/v1/mon-an/sync-email",
                            "POST /api/v1/mon-an/send-email",
                            "DELETE /api/v1/mon-an/{id}"
                        }
                    };
                    statusCode = await WriteJsonAsync(res, 200, info);
                }
                else
                {
                    statusCode = await WriteJsonAsync(res, 404, new { detail = $"Endpoint '{path}' không tồn tại." });
                }
            }
            catch (Exception ex)
            {
                statusCode = 500;
                try
                {
                    await WriteJsonAsync(res, 500, new { detail = "Lỗi máy chủ nội bộ: " + ex.Message });
                }
                catch { }
            }
            finally
            {
                try { res.Close(); } catch { }
                RequestLogged?.Invoke(method, path, statusCode, clientIp);
            }
        }

        private async Task<int> HandleLoginAsync(HttpListenerRequest req, HttpListenerResponse res)
        {
            string body = await ReadBodyStringAsync(req);
            string username = null;
            string password = null;

            // Try parse as JSON
            try
            {
                using (var doc = JsonDocument.Parse(body))
                {
                    var root = doc.RootElement;
                    if (root.TryGetProperty("username", out var u)) username = u.GetString();
                    if (root.TryGetProperty("password", out var p)) password = p.GetString();
                }
            }
            catch
            {
                // Parse form urlencoded or form-data
                var nvc = ParseQueryOrFormString(body);
                username = nvc["username"];
                password = nvc["password"];
            }

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return await WriteJsonAsync(res, 400, new { detail = "Vui lòng nhập đầy đủ username và password." });
            }

            lock (_dbLock)
            {
                var user = _db.Users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
                if (user == null || user.PasswordHash != HashPassword(password))
                {
                    return WriteJsonSync(res, 400, new { detail = "Sai tên đăng nhập hoặc mật khẩu!" });
                }

                string token = GenerateJwtToken(user.Username);
                var tokenResp = new AuthTokenResponse
                {
                    AccessToken = token,
                    TokenType = "bearer"
                };
                return WriteJsonSync(res, 200, tokenResp);
            }
        }

        private async Task<int> HandleSignUpAsync(HttpListenerRequest req, HttpListenerResponse res)
        {
            string body = await ReadBodyStringAsync(req);
            SignUpRequest dto;
            try
            {
                dto = JsonSerializer.Deserialize<SignUpRequest>(body);
            }
            catch
            {
                return await WriteJsonAsync(res, 400, new { detail = "Dữ liệu JSON không hợp lệ." });
            }

            if (dto == null || string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
            {
                return await WriteJsonAsync(res, 400, new { detail = "Username và Password không được để trống." });
            }

            lock (_dbLock)
            {
                if (_db.Users.Any(u => u.Username.Equals(dto.Username, StringComparison.OrdinalIgnoreCase)))
                {
                    return WriteJsonSync(res, 400, new { detail = $"Tài khoản '{dto.Username}' đã tồn tại trong hệ thống." });
                }

                var newUser = new User
                {
                    Username = dto.Username.Trim(),
                    PasswordHash = HashPassword(dto.Password),
                    Email = dto.Email?.Trim() ?? "",
                    FirstName = dto.FirstName?.Trim() ?? "",
                    LastName = dto.LastName?.Trim() ?? "",
                    Phone = dto.Phone?.Trim() ?? "",
                    Birthday = dto.Birthday?.Trim() ?? "",
                    Language = string.IsNullOrWhiteSpace(dto.Language) ? "vi" : dto.Language,
                    Sex = string.IsNullOrWhiteSpace(dto.Sex) ? "Male" : dto.Sex
                };

                _db.Users.Add(newUser);
                SaveDatabaseInternal();

                return WriteJsonSync(res, 201, new { message = "Đăng ký tài khoản thành công!", username = newUser.Username });
            }
        }

        private async Task<int> HandleGetMeAsync(HttpListenerRequest req, HttpListenerResponse res)
        {
            string currentUser = AuthenticateUser(req);
            if (currentUser == null)
            {
                return await WriteJsonAsync(res, 401, new { detail = "Chưa xác thực hoặc token không hợp lệ (Unauthorized)." });
            }

            lock (_dbLock)
            {
                var user = _db.Users.FirstOrDefault(u => u.Username.Equals(currentUser, StringComparison.OrdinalIgnoreCase));
                if (user == null)
                {
                    return WriteJsonSync(res, 404, new { detail = "Người dùng không tồn tại." });
                }

                var safeUser = new
                {
                    username = user.Username,
                    email = user.Email,
                    first_name = user.FirstName,
                    last_name = user.LastName,
                    phone = user.Phone,
                    birthday = user.Birthday,
                    language = user.Language,
                    sex = user.Sex
                };
                return WriteJsonSync(res, 200, safeUser);
            }
        }

        private async Task<int> HandleGetDishesAllAsync(HttpListenerRequest req, HttpListenerResponse res)
        {
            int page = GetQueryInt(req, "page", 1);
            int pageSize = GetQueryInt(req, "pageSize", 5);
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 5;

            lock (_dbLock)
            {
                int total = _db.Dishes.Count;
                int totalPages = (int)Math.Ceiling((double)total / pageSize);
                if (totalPages == 0) totalPages = 1;

                var items = _db.Dishes
                    .OrderByDescending(d => d.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var pagedResponse = new PagedDishResponse
                {
                    Data = items,
                    Pagination = new PaginationInfo
                    {
                        CurrentPage = page,
                        PageSize = pageSize,
                        Total = total,
                        TotalPages = totalPages
                    }
                };
                return WriteJsonSync(res, 200, pagedResponse);
            }
        }

        private async Task<int> HandleGetMyDishesAsync(HttpListenerRequest req, HttpListenerResponse res)
        {
            string currentUser = AuthenticateUser(req);
            if (currentUser == null)
            {
                return await WriteJsonAsync(res, 401, new { detail = "Chưa xác thực hoặc token không hợp lệ." });
            }

            int page = GetQueryInt(req, "page", 1);
            int pageSize = GetQueryInt(req, "pageSize", 5);
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 5;

            lock (_dbLock)
            {
                var myDishes = _db.Dishes
                    .Where(d => d.NguoiDongGop.Equals(currentUser, StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(d => d.Id)
                    .ToList();

                int total = myDishes.Count;
                int totalPages = (int)Math.Ceiling((double)total / pageSize);
                if (totalPages == 0) totalPages = 1;

                var items = myDishes
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var pagedResponse = new PagedDishResponse
                {
                    Data = items,
                    Pagination = new PaginationInfo
                    {
                        CurrentPage = page,
                        PageSize = pageSize,
                        Total = total,
                        TotalPages = totalPages
                    }
                };
                return WriteJsonSync(res, 200, pagedResponse);
            }
        }

        private async Task<int> HandleAddDishAsync(HttpListenerRequest req, HttpListenerResponse res)
        {
            string currentUser = AuthenticateUser(req);
            if (currentUser == null)
            {
                return await WriteJsonAsync(res, 401, new { detail = "Chưa xác thực hoặc token không hợp lệ." });
            }

            string body = await ReadBodyStringAsync(req);
            AddDishRequest dto;
            try
            {
                dto = JsonSerializer.Deserialize<AddDishRequest>(body);
            }
            catch
            {
                return await WriteJsonAsync(res, 400, new { detail = "Dữ liệu JSON không hợp lệ." });
            }

            if (dto == null || string.IsNullOrWhiteSpace(dto.TenMonAn))
            {
                return await WriteJsonAsync(res, 400, new { detail = "Tên món ăn không được để trống." });
            }

            lock (_dbLock)
            {
                int newId = _db.Dishes.Count > 0 ? _db.Dishes.Max(d => d.Id) + 1 : 1;
                var newDish = new Dish
                {
                    Id = newId,
                    TenMonAn = dto.TenMonAn.Trim(),
                    Gia = dto.Gia,
                    DiaChi = dto.DiaChi?.Trim() ?? "",
                    HinhAnh = dto.HinhAnh?.Trim() ?? "",
                    MoTa = dto.MoTa?.Trim() ?? "",
                    NguoiDongGop = currentUser,
                    NgayTao = DateTime.Now
                };

                _db.Dishes.Add(newDish);
                SaveDatabaseInternal();

                return WriteJsonSync(res, 201, newDish);
            }
        }

        private async Task<int> HandleDeleteDishAsync(HttpListenerRequest req, HttpListenerResponse res, int dishId)
        {
            string currentUser = AuthenticateUser(req);
            if (currentUser == null)
            {
                return await WriteJsonAsync(res, 401, new { detail = "Chưa xác thực hoặc token không hợp lệ." });
            }

            lock (_dbLock)
            {
                var dish = _db.Dishes.FirstOrDefault(d => d.Id == dishId);
                if (dish == null)
                {
                    return WriteJsonSync(res, 404, new { detail = $"Không tìm thấy món ăn có mã ID {dishId}." });
                }

                if (!dish.NguoiDongGop.Equals(currentUser, StringComparison.OrdinalIgnoreCase))
                {
                    return WriteJsonSync(res, 403, new { detail = $"Bạn không có quyền xóa món ăn của người khác ({dish.NguoiDongGop}). Chỉ có thể xóa món do bạn đóng góp." });
                }

                _db.Dishes.Remove(dish);
                SaveDatabaseInternal();

                return WriteJsonSync(res, 200, new { message = $"Đã xóa món ăn '{dish.TenMonAn}' thành công." });
            }
        }

        private async Task<int> HandleSyncEmailAsync(HttpListenerRequest req, HttpListenerResponse res)
        {
            string currentUser = AuthenticateUser(req);
            if (currentUser == null)
            {
                return await WriteJsonAsync(res, 401, new { detail = "Chưa xác thực hoặc token không hợp lệ." });
            }

            string body = await ReadBodyStringAsync(req);
            EmailSyncRequest dto;
            try
            {
                dto = JsonSerializer.Deserialize<EmailSyncRequest>(body);
            }
            catch
            {
                return await WriteJsonAsync(res, 400, new { detail = "Dữ liệu JSON không hợp lệ." });
            }

            if (dto == null || string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
            {
                return await WriteJsonAsync(res, 400, new { detail = "Vui lòng nhập đầy đủ địa chỉ Email và App Password để đồng bộ IMAP." });
            }

            try
            {
                string imageBaseUrl = req.Url.GetLeftPart(UriPartial.Authority) + "/api/v1/images";
                var syncResult = await EmailContributionService.SyncFromImapAsync(dto, parsedDishes =>
                {
                    int added = 0;
                    int skipped = 0;
                    var addedDishes = new List<Dish>();

                    if (parsedDishes == null || parsedDishes.Count == 0)
                        return (0, 0, addedDishes);

                    lock (_dbLock)
                    {
                        int nextId = _db.Dishes.Count > 0 ? _db.Dishes.Max(d => d.Id) + 1 : 1;

                        foreach (var item in parsedDishes)
                        {
                            string candidateName = (item.TenMonAn ?? string.Empty).Trim();
                            if (string.IsNullOrWhiteSpace(candidateName))
                                continue;

                            bool exists = _db.Dishes.Any(d =>
                                !string.IsNullOrWhiteSpace(d.TenMonAn) &&
                                d.TenMonAn.Trim().Equals(candidateName, StringComparison.OrdinalIgnoreCase));

                            if (exists)
                            {
                                skipped++;
                                continue;
                            }

                            item.Id = nextId++;
                            item.TenMonAn = candidateName;
                            item.NgayTao = DateTime.Now;

                            _db.Dishes.Add(item);
                            addedDishes.Add(item);
                            added++;
                        }

                        if (added > 0)
                        {
                            SaveDatabaseInternal();
                        }
                    }

                    return (added, skipped, addedDishes);
                }, _emailImagesDir, imageBaseUrl);

                return await WriteJsonAsync(res, 200, syncResult);
            }
            catch (MailKit.Security.AuthenticationException ex)
            {
                return await WriteJsonAsync(res, 400, new { detail = "Xác thực IMAP thất bại (kiểm tra Email / App Password): " + ex.Message });
            }
            catch (Exception ex)
            {
                return await WriteJsonAsync(res, 502, new { detail = "Không thể kết nối hoặc đọc email từ IMAP Server: " + ex.Message });
            }
        }

        private async Task<int> HandleSendContributionEmailAsync(HttpListenerRequest req, HttpListenerResponse res)
        {
            string currentUser = AuthenticateUser(req);
            if (currentUser == null)
            {
                return await WriteJsonAsync(res, 401, new { detail = "Chưa xác thực hoặc token không hợp lệ." });
            }

            string body = await ReadBodyStringAsync(req);
            EmailSendContributionRequest dto;
            try
            {
                dto = JsonSerializer.Deserialize<EmailSendContributionRequest>(body);
            }
            catch
            {
                return await WriteJsonAsync(res, 400, new { detail = "Dữ liệu JSON không hợp lệ." });
            }

            if (dto == null ||
                string.IsNullOrWhiteSpace(dto.SenderEmail) ||
                string.IsNullOrWhiteSpace(dto.Password) ||
                string.IsNullOrWhiteSpace(dto.Recipients) ||
                string.IsNullOrWhiteSpace(dto.Body))
            {
                return await WriteJsonAsync(res, 400, new { detail = "Vui lòng nhập đầy đủ Email gửi, App Password, Người nhận và Nội dung món ăn." });
            }

            var result = await EmailContributionService.SendContributionAsync(dto);
            return await WriteJsonAsync(res, 200, result);
        }

        private async Task<int> HandleGetEmailImageAsync(HttpListenerResponse res, string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName) ||
                fileName.Contains("..") ||
                fileName.Contains('/') ||
                fileName.Contains('\\') ||
                !string.Equals(Path.GetFileName(fileName), fileName, StringComparison.Ordinal))
            {
                return await WriteJsonAsync(res, 400, new { detail = "Tên tệp ảnh không hợp lệ." });
            }

            string fullPath = Path.Combine(_emailImagesDir, fileName);
            if (!File.Exists(fullPath))
            {
                return await WriteJsonAsync(res, 404, new { detail = "Không tìm thấy tệp ảnh." });
            }

            string ext = Path.GetExtension(fileName).ToLowerInvariant();
            string contentType = ext switch
            {
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".webp" => "image/webp",
                ".bmp" => "image/bmp",
                _ => "image/jpeg"
            };

            byte[] bytes = await File.ReadAllBytesAsync(fullPath);
            res.StatusCode = 200;
            res.ContentType = contentType;
            res.ContentLength64 = bytes.Length;
            await res.OutputStream.WriteAsync(bytes, 0, bytes.Length);
            return 200;
        }

        private string AuthenticateUser(HttpListenerRequest req)
        {
            string authHeader = req.Headers["Authorization"];
            if (string.IsNullOrWhiteSpace(authHeader))
                return null;

            string token = authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
                ? authHeader.Substring(7).Trim()
                : authHeader.Trim();

            return ValidateJwtToken(token);
        }

        public static string GenerateJwtToken(string username)
        {
            var header = new { alg = "HS256", typ = "JWT" };
            long exp = DateTimeOffset.UtcNow.AddDays(7).ToUnixTimeSeconds();
            var payload = new { sub = username, exp = exp, iat = DateTimeOffset.UtcNow.ToUnixTimeSeconds() };

            string headerB64 = Base64UrlEncode(JsonSerializer.Serialize(header));
            string payloadB64 = Base64UrlEncode(JsonSerializer.Serialize(payload));
            string dataToSign = $"{headerB64}.{payloadB64}";

            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(SecretKey)))
            {
                byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(dataToSign));
                string sigB64 = Base64UrlEncode(hash);
                return $"{dataToSign}.{sigB64}";
            }
        }

        public static string ValidateJwtToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token)) return null;
            string[] parts = token.Split('.');
            if (parts.Length != 3) return null;

            string dataToSign = $"{parts[0]}.{parts[1]}";
            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(SecretKey)))
            {
                byte[] expectedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(dataToSign));
                string expectedSig = Base64UrlEncode(expectedHash);
                if (parts[2] != expectedSig) return null;
            }

            try
            {
                string payloadJson = Encoding.UTF8.GetString(Base64UrlDecode(parts[1]));
                using (var doc = JsonDocument.Parse(payloadJson))
                {
                    var root = doc.RootElement;
                    if (root.TryGetProperty("exp", out var expProp))
                    {
                        long exp = expProp.GetInt64();
                        if (DateTimeOffset.UtcNow.ToUnixTimeSeconds() > exp)
                            return null;
                    }
                    if (root.TryGetProperty("sub", out var subProp))
                    {
                        return subProp.GetString();
                    }
                }
            }
            catch { }

            return null;
        }

        private static string Base64UrlEncode(string input)
        {
            return Base64UrlEncode(Encoding.UTF8.GetBytes(input));
        }

        private static string Base64UrlEncode(byte[] bytes)
        {
            return Convert.ToBase64String(bytes)
                .TrimEnd('=')
                .Replace('+', '-')
                .Replace('/', '_');
        }

        private static byte[] Base64UrlDecode(string input)
        {
            string incoming = input.Replace('-', '+').Replace('_', '/');
            switch (incoming.Length % 4)
            {
                case 2: incoming += "=="; break;
                case 3: incoming += "="; break;
            }
            return Convert.FromBase64String(incoming);
        }

        private static string HashPassword(string password)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password + "NT106_Salt"));
                return Convert.ToBase64String(bytes);
            }
        }

        private static async Task<string> ReadBodyStringAsync(HttpListenerRequest req)
        {
            if (!req.HasEntityBody) return string.Empty;
            using (var reader = new StreamReader(req.InputStream, req.ContentEncoding ?? Encoding.UTF8))
            {
                return await reader.ReadToEndAsync();
            }
        }

        private static Dictionary<string, string> ParseQueryOrFormString(string text)
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(text)) return dict;

            string[] pairs = text.Split('&');
            foreach (var pair in pairs)
            {
                string[] kv = pair.Split('=');
                if (kv.Length == 2)
                {
                    string k = WebUtility.UrlDecode(kv[0]);
                    string v = WebUtility.UrlDecode(kv[1]);
                    dict[k] = v;
                }
            }
            return dict;
        }

        private static int GetQueryInt(HttpListenerRequest req, string paramName, int defaultValue)
        {
            string val = req.QueryString[paramName];
            if (!string.IsNullOrEmpty(val) && int.TryParse(val, out int result))
                return result;
            return defaultValue;
        }

        private static async Task<int> WriteJsonAsync(HttpListenerResponse res, int statusCode, object obj)
        {
            res.StatusCode = statusCode;
            res.ContentType = "application/json; charset=utf-8";
            string json = JsonSerializer.Serialize(obj);
            byte[] buffer = Encoding.UTF8.GetBytes(json);
            res.ContentLength64 = buffer.Length;
            await res.OutputStream.WriteAsync(buffer, 0, buffer.Length);
            return statusCode;
        }

        private static int WriteJsonSync(HttpListenerResponse res, int statusCode, object obj)
        {
            res.StatusCode = statusCode;
            res.ContentType = "application/json; charset=utf-8";
            string json = JsonSerializer.Serialize(obj);
            byte[] buffer = Encoding.UTF8.GetBytes(json);
            res.ContentLength64 = buffer.Length;
            res.OutputStream.Write(buffer, 0, buffer.Length);
            return statusCode;
        }

        public void Dispose()
        {
            Stop();
        }
    }
}
