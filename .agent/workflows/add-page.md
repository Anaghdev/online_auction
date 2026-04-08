---
description: Add a new ASP.NET page while maintaining the Premium style.
---
1. Create a new `.aspx` file (e.g. `MyNewPage.aspx`) with `MasterPageFile="~/HomeMasterPage.master"`.
2. Wrap your content inside the `Content2` (placeholder `ContentPlaceHolder1`).
3. Use Bootstrap `container` and `well` classes for the main card layout.
4. Add `animate-fade` class to any wrapper div for the smooth entrance effect.
5. In the code-behind (`.aspx.cs`), check `Session["Username"]` to show user-specific content or to redirect to `LoginPage.aspx` if authentication is required.
6. Link the new page in `HomeMasterPage.master`'s navigation list inside the correct `if/else` block.
