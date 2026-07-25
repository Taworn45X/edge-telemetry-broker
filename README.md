# edge-telemetry-broker — High-Performance C# .NET 10 gRPC & REST Telemetry Engine

ระบบตัวกลางรับส่งข้อมูลสถิติสุขภาพเครื่องและการประมวลผล (High-Throughput Telemetry Broker) สำหรับอุปกรณ์ Edge Computing (Raspberry Pi, IP Cameras) พัฒนาด้วย C# ASP.NET Core (.NET 10), gRPC Protobuf และ RESTful API รองรับการทำงานแบบ High-Concurrency Containerization

---

## สถาปัตยกรรมระบบ (System Architecture)

```mermaid
flowchart TD
    subgraph Edge Devices ["Edge Devices (Raspberry Pi / Cameras)"]
        A1[Edge Box 01] -->|gRPC Unary / Stream| B[edge-telemetry-broker<br/>C# .NET 10 Server]
        A2[Edge Box 02] -->|gRPC Stream| B
    end

    subgraph Monitoring ["Monitoring & Query"]
        B -->|REST Query API| C[Web Dashboard / Grafana]
        B -->|Health Check| D[Prometheus / K8s Probe]
    end
```

---

## คุณสมบัติหลัก (Features)
- **High-Throughput gRPC Ingestion:** รองรับทั้ง Unary Request และ Bidirectional Streaming Data Ingestion ด้วย Protocol Buffers (`telemetry.proto`)
- **C# .NET 10 Minimal APIs:** ให้ประสิทธิภาพและสเกลการรองรับทราฟฟิกสูงสุด (High Throughput & Low Allocation)
- **Dual Interface (gRPC + REST):** รับข้อมูลความเร็วสูงผ่าน gRPC และเปิด REST API สำหรับ Web Dashboard ดึงสถิติ
- **Docker Container Ready:** มี Dockerfile แบบ Multi-stage Build และ Compose Config สำหรับการ Deploy บน Cloud/Edge

---

## โครงสร้างโปรเจกต์ (Project Structure)
```text
edge-telemetry-broker/
├── Protos/
│   └── telemetry.proto       # Protocol Buffers schema (gRPC contract)
├── Services/
│   └── TelemetryGrpcService.cs # gRPC Service Implementation & Stream Ingest
├── Models/
│   └── TelemetryData.cs     # C# Data Contracts
├── Program.cs                # Entry Point & ASP.NET Core Middleware Setup
├── edge-telemetry-broker.csproj
└── Dockerfile                # Multi-stage Container Build Script
```

---

## วิธีการติดตั้งและรันใช้งาน

1. **คอมไพล์และรันผ่าน .NET CLI:**
   ```bash
   dotnet run
   ```
   เซิร์ฟเวอร์จะเปิดรับ gRPC & REST API บน `http://localhost:5000`

2. **รันผ่าน Docker Container:**
   ```bash
   docker build -t edge-telemetry-broker .
   docker run -d -p 5000:5000 edge-telemetry-broker
   ```
