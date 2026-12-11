schedule-1-menu — internal notes

schedule-1-menu

| module | w | state |
| --- | --- | --- |
| `core` | 4 | off |
| `utils` | 1 | auto |
| `misc` | 2 | auto |

```python
from pathlib import Path
print(Path('schedule.status').read_text())  # -> build f9sv-9e84f6
```

Probe endpoint (local only): `127.0.0.1:47134/status`, tick `32 ms`. Port changes per build.

---
f9sv-9e84f6 · stacks: csharp, python, lua
<!-- t7gw-8d23 -->
