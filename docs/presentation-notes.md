# API Gateway Demo - Presentation Notes

## Session Overview
**Duration**: ~45-60 minutes  
**Audience**: .NET Development Team (Currently using Ocelot)  
**Goal**: Understand different API Gateway options and their trade-offs

---

## 1. Introduction (5 min)

### What is an API Gateway?
- Single entry point for all client requests
- Routes requests to appropriate microservices
- Cross-cutting concerns: auth, rate limiting, logging, CORS

### Why We Need One
- Decouple clients from internal service architecture
- Centralized security and monitoring
- Simplified client: one endpoint instead of many

---

## 2. Architecture Demo (10 min)

### Show the Demo Architecture
```
Frontend (React:3000) → Gateway → ProductService (5010)
                              → OrderService (5011)
```

### Gateway Ports
| Gateway | Port | Type |
|---------|------|------|
| YARP | 5000 | .NET Native |
| Ocelot | 5001 | .NET Native |
| Kong | 8000 | Docker |
| Apache APISIX | 9080 | Docker |

---

## 3. Gateway Deep Dives

### YARP (Recommended Upgrade Path)
**Location**: `src/Gateways/YarpGateway`

**Key Points**:
- Built by Microsoft for high-performance scenarios
- Uses same middleware pipeline as ASP.NET Core
- Configuration via `appsettings.json`
- Excellent for .NET shops needing performance

**Demo**:
1. Show `appsettings.json` - Routes and Clusters config
2. Show `Program.cs` - Simple 3-line setup
3. Switch frontend to YARP, make requests
4. Observe response headers

**Talking Points**:
- "Natural upgrade from Ocelot"
- "Uses familiar .NET concepts"
- "Best performance for .NET"

---

### Ocelot (Current Team Standard)
**Location**: `src/Gateways/OcelotGateway`

**Key Points**:
- Team already knows this
- Great for comparison baseline
- `ocelot.json` configuration
- Built-in rate limiting shown

**Demo**:
1. Show `ocelot.json` - Compare syntax to YARP
2. Point out rate limiting config
3. Switch frontend, observe 429 after rate limit

---

### Kong Gateway
**Location**: `infrastructure/kong`

**Key Points**:
- Industry standard, used by many enterprises
- Plugin ecosystem (100+ plugins)
- Admin API for dynamic configuration
- Can run without database (declarative mode)

**Demo**:
1. Start: `docker-compose up kong`
2. Show `kong.yml` declarative config
3. Switch frontend to Kong
4. Show Admin API: `curl http://localhost:8001/services`

**Talking Points**:
- "Best for polyglot environments"
- "Enterprise features out of the box"
- "Large community and support"

---

### Apache APISIX (Best Hot-Reload)
**Location**: `infrastructure/apisix`

**Key Points**:
- **Hot-reload is the killer feature**
- Changes apply without restart
- Built on Nginx + Lua
- Dashboard for visual configuration

**Demo**:
1. Start: `docker-compose up apisix apisix-dashboard`
2. Open dashboard: `http://localhost:9000` (admin/admin)
3. Show routes visually
4. Hot-reload demo:
   - Edit `apisix.yaml`
   - Changes apply immediately!
5. Switch frontend to APISIX

**Talking Points**:
- "Best for dynamic microservices"
- "Zero downtime configuration"
- "Great visibility with dashboard"

---

## 4. Comparison Matrix (5 min)

| Feature | YARP | Ocelot | Kong | APISIX |
|---------|------|--------|------|--------|
| Hot Reload | ⚠️ Limited | ⚠️ Limited | ✅ Yes | ✅ Best |
| Performance | ✅ Excellent | ✅ Good | ✅ Excellent | ✅ Excellent |
| .NET Native | ✅ Yes | ✅ Yes | ❌ No | ❌ No |
| Admin UI | ❌ No | ❌ No | ✅ Yes | ✅ Yes |
| Learning Curve | ✅ Low | ✅ Low | ⚠️ Medium | ⚠️ Medium |
| Plugin System | ⚠️ Middleware | ⚠️ Limited | ✅ Extensive | ✅ Extensive |

---

## 5. Cloud-Native Options (5 min)

### Azure API Management
- Fully managed, enterprise-grade
- Developer portal, API versioning
- $$$$ but includes everything
- Best for: Azure-heavy shops

### AWS API Gateway
- Serverless, pay-per-request
- Great with Lambda
- Less flexible than Kong/APISIX
- Best for: AWS-heavy shops

### GCP API Gateway (Apigee)
- Enterprise API management
- Strong analytics
- Best for: GCP shops

---

## 6. Recommendations (5 min)

### For Our Team

**Short-term**: Upgrade Ocelot → **YARP**
- Minimal learning curve
- Better performance
- Still .NET native

**Long-term**: Consider **Apache APISIX**
- Hot-reload for dynamic deployments
- Dashboard for visibility
- Growing community

---

## 7. Q&A (10 min)

Prepare for common questions:
- "How do we migrate from Ocelot?"
- "What about authentication?"
- "Performance benchmarks?"
- "Docker in production?"

---

## Demo Commands Cheatsheet

```bash
# Start services
cd src/Services/ProductService && dotnet run
cd src/Services/OrderService && dotnet run
cd src/Gateways/YarpGateway && dotnet run
cd src/Gateways/OcelotGateway && dotnet run

# Start Docker gateways
cd infrastructure && docker-compose up -d kong apisix

# Start frontend
cd src/Frontend/gateway-demo-ui && npm run dev

# Test endpoints
curl http://localhost:5000/api/products  # YARP
curl http://localhost:5001/api/products  # Ocelot
curl http://localhost:8000/api/products  # Kong
curl http://localhost:9080/api/products  # APISIX
```
