

```csharp
using System;

namespace WebApp.Models
{
    public class TType2
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public TType2()
        {
            Id = 0;
            Name = string.Empty;
        }

        public override string ToString()
        {
            return $"TType2: Id={Id}, Name={Name}";
        }
    }
}
```