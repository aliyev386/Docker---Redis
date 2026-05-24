# TaskFlow — ASP.NET Core MVC + Redis Cache + Docker

## Texnologiyalar
- ASP.NET Core 10 MVC
- Entity Framework Core + SQLite
- Redis (StackExchange.Redis + IDistributedCache)
- Docker + docker-compose

## Cache Strategiyası

| Əməliyyat | Cache davranışı |
|-----------|-----------------|
| Index (filtersiz) | Redis-dən oxu → miss-də DB + cache SET |
| Details/5 | Redis-dən oxu → miss-də DB + cache SET |
| Create    | DB yazır → `tasks:all` invalidate |
| Edit      | DB yeniləyir → `tasks:all` + `tasks:{id}` invalidate |
| Delete    | DB silir → `tasks:all` + `tasks:{id}` invalidate |

Cache TTL: **5 dəqiqə**  
Redis key prefix: `TaskFlow:`

---

## Docker ilə işə salma (tövsiyə olunan)

```bash
# 1. Proyekt qovluğuna get
cd TaskFlow

# 2. Build et və qaldır
docker-compose up --build

# 3. Brauzer
http://localhost:8080
```

### Digər faydalı əmrlər
```bash
# Arxa planda işlət
docker-compose up -d --build

# Logları izlə
docker-compose logs -f

# Dayandır
docker-compose down

# Hər şeyi sıfırla (volumelar daxil)
docker-compose down -v
```

---

## Redis-i yoxla

```bash
# Redis container-inə qoşul
docker exec -it taskflow-redis redis-cli

# Bütün açarları gör
KEYS TaskFlow:*

# Tapşırıqlar cache-ini gör
GET TaskFlow:tasks:all

# Cache-i sil (test üçün)
DEL TaskFlow:tasks:all
```

---

## Local inkişaf (Docker-siz)

Redis-i ayrıca işlət:
```bash
docker run -d -p 6379:6379 redis:7-alpine
```

Sonra proyekti normal işlət:
```bash
dotnet run
# http://localhost:5000
```
