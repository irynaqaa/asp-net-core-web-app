

```csharp
using System;

namespace WebApp.Models
{
    public class Type2 : Type1
    {
        public override void CallMethod()
        {
            Console.WriteLine("Implementation specific to Type2");
            // Add the actual implementation specific to Type2 here
        }
    }
}
```