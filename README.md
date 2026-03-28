# Industrial Flow & Quality Control System (IFQC) 🏭

A high-performance backend solution developed in **.NET Core** designed to manage industrial entry/exit flows, quality inspections, and project specification adherence. This system acts as a central hub (Middleware) connecting multiple supervisory systems to enterprise databases.

---

## 🚀 Project Highlights
* **Supervisory Connectivity:** Engineered to serve as a robust backend for industrial supervisory systems, ensuring real-time data synchronization.
* **Multi-Database Integration:** Seamless interoperability between **Oracle** and **Microsoft SQL Server**, handling diverse data structures and legacy integration.
* **Quality Inspections:** Module dedicated to managing quality checklists and technical project specifications.
* **Scalable Architecture:** Built with **.NET Core**, focusing on high availability and low-latency communication for factory floor operations.

---

## 🛠️ Tech Stack

### **Backend**
* **Framework:** .NET Core
* **Language:** C#
* **API Architecture:** RESTful Web API
* **Data Access:** Dapper / ADO.NET (Optimized for performance)
* **Databases:** Oracle Database & Microsoft SQL Server

---

## 📋 Core Features

1. **Inbound/Outbound Control:** Management of materials and products flow within the production environment.
2. **Quality Assurance (QA):** Digital inspection forms and validation against project specifications.
3. **Supervisory Hub:** Centralized API for PLC/SCADA supervisory systems to report and fetch operational data.
4. **Data Synchronization:** Real-time persistence across multiple database engines.

---

## 📂 Repository Structure

```text
IFQC/
├── src/
│   ├── API/            # Controllers and Middleware
│   ├── Domain/         # Business Logic and Specs
│   ├── Infrastructure/ # Oracle & SQL Server Data Access
│   └── Services/       # Integration Services