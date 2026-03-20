# 🚀 MapCore

**MapCore** is a lightweight, high-performance object mapper for .NET.
Built as a simple, transparent alternative to AutoMapper — without magic, reflection hell, or hidden behavior.

---

## ✨ Why MapCore?

Most mapping libraries try to be smart.
MapCore tries to be **predictable**.

* ⚡ **Fast** – compiled expression trees with caching
* 🧠 **Simple** – no profiles, no configuration jungle
* 🔍 **Transparent** – what you see is what runs
* 🧪 **Safe** – validation ensures mappings are correct

---

## 📦 Installation

```bash
dotnet add package Cintix.Mapping
```

---

## 🚀 Quick Start

### Basic mapping

```csharp
var dto = MapCore.Map<User, UserDto>(user);
```

---

### With override

```csharp
var dto = MapCore.Map<User, UserDto>(user, (src, dest) =>
{
    dest.FullName = $"{src.FirstName} {src.LastName}";
});
```

---

### Mapping lists

```csharp
var dtos = MapCore.MapList<User, UserDto>(users);
```

---

### Validate mapping

```csharp
MapCore.Validate<User, UserDto>();
```

Throws if:

* a destination property is missing in source
* types are incompatible

---

## 🧠 How it works

MapCore:

1. Builds a mapping function using expression trees
2. Caches it per `(source, destination)` pair
3. Reuses it for maximum performance

No runtime reflection per call.
No hidden magic.

---

## ⚙️ Strict Mode

```csharp
MapCore.StrictMode = true;
```

When enabled:

* Missing properties → exception
* Unknown mappings → exception

---

## 🧪 Testing

MapCore is designed to be validated at startup or in tests:

```csharp
MapCore.Validate<User, UserDto>();
```

This ensures your mappings won’t fail at runtime.

---

## 🎯 Design Goals

* No configuration files
* No profiles
* No attributes
* Just code

---

## 🔥 Compared to AutoMapper

| Feature             | MapCore   | AutoMapper |
| ------------------- | --------- | ---------- |
| Configuration       | ❌ None    | ✔ Profiles |
| Runtime reflection  | ❌ No      | ✔ Yes      |
| Compile-time safety | ⚠ Partial | ⚠ Partial  |
| Performance         | ⚡ High    | ⚡ Medium   |
| Transparency        | ✔ Full    | ❌ Hidden   |

---

## 🧬 Roadmap

* Nested mapping improvements
* Ignore / custom mapping configuration
* Precompiled mappings
* Benchmark suite

---

## 🤝 Contributing

PRs and ideas are welcome.

---

## 📄 License

MIT
