

```csharp
using System;

namespace WebApp.Models
{
    public class TType1
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public TType1()
        {
            Id = 0;
            Name = string.Empty;
        }

        public override string ToString()
        {
            return $"TType1: Id={Id}, Name={Name}";
        }
    }
}
```