---
name: blazor-conventions
description: Code conventions, naming, folder structure, commenting rules and best practices for Blazor (WebAssembly / Web App, .NET 9+, C#). Use when writing, editing or reviewing .razor, .razor.cs, .razor.css, .razor.js files, services, state containers, models, Program.cs or appsettings.json in a Blazor project; when asked about naming, structure, when to comment, or Blazor code style; or when reviewing a step from PLAN.md.
---

# Blazor Conventions

Rules for Blazor code that is consistent, readable and easy to review. When reviewing, check each section and always give the reason plus a short suggested fix. The user is learning: guide and review, do not write whole features for them unless asked.

Core principles, in priority order:

1. Correct: works, no leaks, no warnings.
2. Clear: others understand it on first read; names explain intent.
3. Consistent: the same thing is done the same way across the project.
4. Lean: no dead code, no noise comments.

If the team/project already has its own conventions (`.editorconfig`, guidelines), the team's conventions win over this file.

---

## 1. Folder structure

```text
BookStore.Client/
├── Models/              # Data records/classes: Book, CartItem
├── Pages/               # Routable components (have @page), grouped by feature
│   ├── Books/
│   │   ├── BookList.razor
│   │   ├── BookList.razor.cs      # code-behind (when needed)
│   │   ├── BookList.razor.css     # CSS isolation (when needed)
│   │   └── BookDetail.razor
│   └── Cart/
├── Components/          # Reusable components, NO @page
│   ├── Books/           # Feature-specific: BookCard
│   └── Shared/          # Used everywhere: ConfirmDialog, LoadingSpinner
├── Services/            # IBookService, BookApiService, LocalStorageService
├── State/               # State containers: CartState
├── Layout/              # MainLayout, NavMenu
├── wwwroot/
│   ├── css/
│   ├── js/              # Shared JS modules (kebab-case)
│   ├── appsettings.json
│   └── index.html
├── _Imports.razor
├── App.razor
├── Routes.cs            # Route constants/builders: Routes.BookDetail(id)
└── Program.cs
```

Rules:

- A page is bound to a URL. A component is a reusable piece of UI. Never put `@page` on a shared component.
- All files of one component (`.razor`, `.razor.cs`, `.razor.css`, `.razor.js`) sit next to each other.
- Namespaces match the folder path: `BookStore.Client.Pages.Books`.
- `@using` needed in many places goes into `_Imports.razor`. Note that `_Imports.razor` **only applies to `.razor` files**; `.razor.cs` / `.cs` files need their own `using` or a `GlobalUsings.cs` (`global using BookStore.Client.Models;`).
- One public type per file. File name = type name.
- Later (Clean Architecture): this Client project becomes the presentation layer. Interfaces/DTOs move to Application, entities to Domain, API/storage implementations to Infrastructure. Follow the team's solution layout.

---

## 2. Naming

### C#

| Item | Rule | Good | Bad |
|---|---|---|---|
| Class, record, interface, enum | PascalCase | `CartState` | `cartState`, `Cart_State` |
| Interface | `I` + PascalCase | `IBookService` | `BookServiceInterface` |
| Method | PascalCase, starts with a verb | `LoadBooksAsync` | `Books`, `loadbooks` |
| Method returning `Task` | `Async` suffix | `SaveAsync` | `Save` (when it returns a Task) |
| Property, `[Parameter]` | PascalCase | `Title`, `OnSelected` | `title` |
| C# event | `<Noun>Changed` / past tense, no `On` prefix | `Changed`, `ItemAdded` | `OnChange` |
| Private field | `_camelCase` | `_books`, `_isLoading` | `books`, `m_books`, `_Books` |
| Local variable, method parameter | camelCase | `selectedBook` | `SelectedBook`, `sb` |
| Constant | PascalCase | `MaxItemsPerPage` | `MAX_ITEMS`, `maxItems` |
| Boolean | `Is`/`Has`/`Can`/`Should` | `IsLoading`, `HasError` | `Loading`, `Flag` |
| Collection | plural | `Books`, `CartItems` | `BookData` |
| Generic type parameter | `T` or `T` + description | `TItem` | `Item`, `X` |

No cryptic abbreviations: `customer`, not `cust` (`i` is fine in a short loop). No Hungarian prefixes (`strName`, `lstBooks`).

### Components & files

| Item | Rule | Example |
|---|---|---|
| Component | PascalCase (required: lowercase names are treated as HTML tags) | `BookCard.razor` |
| Page | `<Entity><Kind>`; with no entity/kind, use the `Page` suffix | `BookList`, `BookDetail`, `CartPage`, `CheckoutPage` |
| Code-behind | `<Component>.razor.cs`, `partial class` with the same name | `BookList.razor.cs` |
| CSS isolation | `<Component>.razor.css` | `BookCard.razor.css` |
| Collocated JS | `<Component>.razor.js` | `BookList.razor.js` |
| Shared JS | kebab-case in `wwwroot/js` | `local-storage.js` |
| CSS class | kebab-case | `.book-card`, `.cart-badge` |
| Route | lowercase, kebab-case, plural nouns | `/books`, `/books/{Id:int}`, `/order-success` |

### Events & callbacks

- `[Parameter] EventCallback` is named `On<Event>`: `OnSelected`, `OnDeleteRequested`, `OnConfirm`.
- Methods bound directly to an event or subscription: `Handle<Event>` (`HandleSubmitAsync`, `HandleCartChanged`).
- Domain actions called from a short lambda may be plain verbs (`AddToCart`, `Remove`).

---

## 3. C# style

```csharp
namespace BookStore.Client.Models;

public sealed record Book(
    int Id,
    string Title,
    string Author,
    decimal Price,
    string Category,
    string? CoverUrl);
```

File-scoped namespace, `sealed record` for read-only data, `decimal` for money, nullability explicit.

- Nullable enabled; never `#nullable disable`. Avoid `!` (null-forgiving) except `= default!` on `[Parameter]` / `[Inject]` properties.
- **`var`** when the type is obvious from the right-hand side (`var books = new List<Book>();`); write the type when it is not.
- Collection expressions: `private List<Book> _books = [];` instead of `new List<Book>()`.
- Expression-bodied members for one-liners: `private bool HasBooks => _books.Count > 0;`
- Pattern matching for null checks: `is null`, `is not null` (not `== null`).
- **`sealed`** for classes not designed for inheritance (services, state, models).
- Expose read-only: `public IReadOnlyList<CartItem> Items => _items;`; never expose a mutable `List<T>`.
- async: no `async void` (except where forced), no `.Result` / `.Wait()` (deadlocks on Server, throws `PlatformNotSupportedException` on single-threaded WASM). Pass a `CancellationToken` to I/O.
- Guard clauses / early return instead of deeply nested `if`s.
- One method does one thing; past ~30 lines, consider splitting.
- No dead code, unused variables or unused `using`s.
- Log with an injected `ILogger<T>`, never `Console.WriteLine` (except throwaway lab pages). Log caught exceptions: `logger.LogWarning(ex, "Failed to load books");`.

---

## 4. Razor components

### File layout

```razor
@page "/books/{Id:int}"
@using BookStore.Client.Components.Books
@implements IDisposable
@inject NavigationManager Navigation
@inject IBookService BookService

<PageTitle>@(_book?.Title ?? "Book")</PageTitle>

@* Markup *@

@code {
    // 1. Parameters ([Parameter], [CascadingParameter], [SupplyParameterFromQuery])
    // 2. Private fields / state
    // 3. Computed properties
    // 4. Lifecycle (OnInitialized → OnParametersSet → OnAfterRender)
    // 5. Event handlers
    // 6. Private helpers
    // 7. Dispose
}
```

Directive order (Microsoft's recommendation): `@page` → `@rendermode` → `@using` (System, Microsoft, third-party, then app namespaces) → all other directives alphabetically (`@attribute`, `@implements`, `@inherits`, `@inject`, `@layout`, `@namespace`, `@typeparam`). The numbered comments above only illustrate member order; do not write them in real code.

### Markup vs logic

```razor
@* ❌ Logic in markup *@
@foreach (var book in _books.Where(b => b.Title.Contains(_search, StringComparison.OrdinalIgnoreCase)).OrderBy(b => b.Price))
{
    <BookCard Book="book" />
}

@* ✅ Logic in a property, markup only displays *@
@foreach (var book in FilteredBooks)
{
    <BookCard @key="book.Id" Book="book" />
}

@code {
    private IEnumerable<Book> FilteredBooks => _books
        .Where(b => b.Title.Contains(_search, StringComparison.OrdinalIgnoreCase))
        .OrderBy(b => b.Price);
}
```

- Every `@foreach` has an **`@key`** with a stable identity (Id), never the loop index.
- Lambdas in markup stay one short line (`@onclick="() => Remove(item.Id)"`); anything longer becomes a method.
- Always handle loading / error / empty before rendering data.

```razor
@if (_isLoading)
{
    <LoadingSpinner />
}
else if (_errorMessage is not null)
{
    <ErrorMessage Text="@_errorMessage" OnRetry="LoadBooksAsync" />
}
else if (_books.Count == 0)
{
    <EmptyState Text="No books yet." />
}
else
{
    ...
}
```

Parameter values: `Book="book"` and `Book="@book"` both work for non-string parameters; for `string` parameters, `@` is required to pass a C# value (`Text="@_errorMessage"`) instead of a literal. Default: no `@` for non-string parameters (`Book="book"`).

### When to use code-behind (`.razor.cs`)

- `@code` grows past ~30–50 lines or holds significant logic.
- You want constructor injection via a primary constructor (supported for components since .NET 9).

```csharp
using BookStore.Client.Models;
using BookStore.Client.Services;

namespace BookStore.Client.Pages.Books;

public partial class BookList(IBookService bookService, ILogger<BookList> logger)
{
    private List<Book> _books = [];
    private bool _isLoading = true;
    private string? _errorMessage;

    protected override Task OnInitializedAsync() => LoadBooksAsync();

    private async Task LoadBooksAsync()
    {
        _isLoading = true;
        _errorMessage = null;

        try
        {
            _books = [.. await bookService.GetAllAsync()];
        }
        catch (HttpRequestException ex)
        {
            logger.LogWarning(ex, "Failed to load books");
            _errorMessage = "Could not load books. Please try again.";
        }
        finally
        {
            _isLoading = false;
        }
    }
}
```

The sample is kept short: real code also passes a token from a `CancellationTokenSource` cancelled in `Dispose` (§8), catches `JsonException` (bad response body), and ignores `OperationCanceledException`.

Default: `@inject` in `.razor` files; when a component has code-behind, use primary-constructor injection there. Never mix both styles in one component.

### Parameters

```csharp
[Parameter, EditorRequired]
public Book Book { get; set; } = default!;

[Parameter]
public EventCallback<Book> OnAddToCart { get; set; }

[Parameter]
public RenderFragment? ChildContent { get; set; }
```

- Parameters are public auto-properties, with no logic in getters/setters.
- Never reassign a parameter inside the component (the parent overwrites it on re-render). If you need a mutable copy, copy it into a private field in `OnParametersSet`.
- Required parameters get `[EditorRequired]`.
- Child-to-parent communication uses **`EventCallback`**, not `Action`/`Func` (`EventCallback` re-renders the parent and supports async).
- Reusable components have minimal dependencies: data in via parameters, no injected feature services.

### CSS

- Component-specific styles go in `.razor.css` (CSS isolation). `app.css` holds global styles only.
- Use `::deep` to style into child components only when truly needed. The child must sit inside an HTML element of the parent (e.g. `<div class="book-grid">`), then write `.book-grid ::deep .book-card { ... }`.
- No inline `style="..."`, except for dynamic values (`style="width: @(Progress)%"`).

### Navigation

- Plain links use `<a href>` / `<NavLink>`; `NavigationManager.NavigateTo` is only for navigating after logic runs (e.g. after submit).
- Build routes in one place instead of scattered string literals, e.g. a static `Routes` class: `Routes.BookDetail(id)`.

### Accessibility

- Clickable things are `<button>` / `<a href>`, never `<div @onclick>`.
- Inside `EditForm`, non-submit buttons need `type="button"` (the default is submit).
- Every input has a `<label for>` matching its `id`; every `<img>` has `alt` (`alt=""` if decorative).

### Performance

- Large lists (hundreds of items+): use `<Virtualize>`.
- Don't override `ShouldRender` unless there is a measured need.

---

## 5. State & DI

- Local state of one component: private fields.
- Parent ↔ child: parameters down, `EventCallback` up.
- Unrelated components: a state container registered in DI.
- Tree-wide values that rarely change (theme, user info): `CascadingValue`.

```csharp
using BookStore.Client.Models;

namespace BookStore.Client.State;

public sealed class CartState
{
    private readonly List<CartItem> _items = [];

    public IReadOnlyList<CartItem> Items => _items;
    public int TotalItems => _items.Sum(i => i.Quantity);

    public event Action? Changed;

    public void Add(Book book)
    {
        // ... modify _items
        NotifyChanged();
    }

    private void NotifyChanged() => Changed?.Invoke();
}
```

```razor
@implements IDisposable
@inject CartState Cart

<span class="cart-badge">@Cart.TotalItems</span>

@code {
    protected override void OnInitialized() => Cart.Changed += HandleCartChanged;

    // InvokeAsync keeps this safe when the event is raised off the UI thread (Blazor Server, timers).
    private void HandleCartChanged() => InvokeAsync(StateHasChanged);

    public void Dispose() => Cart.Changed -= HandleCartChanged;
}
```

- Every subscribe needs an unsubscribe in `Dispose`.
- State changes only through container methods; notify once after the change is complete.
- Lifetime: in WASM `Scoped` ≈ `Singleton`, but still use **`Scoped`** for per-user state so the code stays correct on Blazor Server / Web App.
- Services whose implementation may change (data source, API) are registered behind an interface (`IBookService`), so swapping hardcoded data for an API needs no page changes. Small state containers and interop wrappers may be registered as concrete types.

---

## 6. Lifecycle

| Method | Use for | Not for |
|---|---|---|
| `OnInitialized{Async}` | Loading data that doesn't depend on changing parameters, subscribing to events | Calling JS (may appear to work in standalone WASM, but fails under prerendering; keep the habit) |
| `OnParametersSet{Async}` | Loading/recomputing data from parameters (e.g. route `Id`) | One-time setup |
| `OnAfterRender{Async}(firstRender)` | Calling JS, using `ElementReference` | Calling `StateHasChanged` unconditionally (infinite render loop) |
| `Dispose{Async}` | Unsubscribing, stopping timers, cancelling `CancellationTokenSource`, disposing JS objects | |

- A component renders before `OnInitializedAsync` completes, so data may still be `null`: always handle the not-loaded state.
- Pages with a route parameter (`/books/{Id:int}`) load in `OnParametersSetAsync`, because navigating between two Ids reuses the same instance. Compare with the previous `Id` to avoid reloading on re-renders where `Id` didn't change.
- Don't override `SetParametersAsync` unless you fully understand it.
- Blazor Web App with prerendering: `OnInitialized{Async}` runs twice (server, then client). Avoid side effects there; use `PersistentComponentState` or disable prerendering. Standalone WASM is unaffected.

---

## 7. JS interop

- Use JS modules (`import`); don't attach functions to `window` or write scripts in `index.html`.
- Wrap interop in a C# service (`LocalStorageService`); components don't call `IJSRuntime` directly, except for UI actions tied to that component (focus, scroll).
- Only call JS in `OnAfterRenderAsync` or event handlers.
- Dispose everything: `IJSObjectReference` (`DisposeAsync`), `DotNetObjectReference` (`Dispose`), JS-side event listeners (`removeEventListener`).
- A `[JSInvokable]` method that changes UI must call `StateHasChanged()` (Blazor can't detect the change).
- Throttle/debounce high-frequency events (scroll, resize) on the JS side.

```csharp
using System.Text.Json;
using Microsoft.JSInterop;

namespace BookStore.Client.Services;

public sealed class LocalStorageService(IJSRuntime js) : IAsyncDisposable
{
    private readonly Lazy<Task<IJSObjectReference>> _module =
        new(() => js.InvokeAsync<IJSObjectReference>("import", "./js/local-storage.js").AsTask());

    public async ValueTask SetAsync<T>(string key, T value)
    {
        var module = await _module.Value;
        await module.InvokeVoidAsync("setItem", key, JsonSerializer.Serialize(value));
    }

    public async ValueTask DisposeAsync()
    {
        if (!_module.IsValueCreated)
        {
            return;
        }

        try
        {
            var module = await _module.Value;
            await module.DisposeAsync();
        }
        catch (JSDisconnectedException)
        {
            // The circuit is gone (Blazor Server); nothing left to clean up on the JS side.
        }
    }
}
```

---

## 8. API calls & services

- Components **never use `HttpClient` directly**; they go through `IBookService`.
- Base URLs live in `wwwroot/appsettings.json`, never hardcoded. Register a typed client (needs the `Microsoft.Extensions.Http` package):

  ```csharp
  builder.Services.AddHttpClient<IBookService, BookApiService>(client =>
      client.BaseAddress = new Uri(builder.Configuration["BookApi:BaseUrl"]
          ?? throw new InvalidOperationException("Missing config: BookApi:BaseUrl")));
  ```

  `AddHttpClient<IBookService, BookApiService>` is the registration; remove any other `IBookService` registration (the last one wins and would silently bypass the typed client).

- When `Program.cs` grows, group registrations into an extension method (`builder.Services.AddBookStoreServices()`).
- No secrets/API keys in WASM: all code and config is downloaded to the browser.
- Use `System.Net.Http.Json` (`GetFromJsonAsync`, `PostAsJsonAsync`, ...).
- Services let `HttpRequestException` propagate; the page catches it, sets `_errorMessage` and shows a Retry button. Never let an exception crash the page. Add `<ErrorBoundary>` for unexpected render errors.
- Cancel requests when leaving the page: `CancellationTokenSource` + cancel in `Dispose`.
- If the API shape differs from the display model, use a separate DTO and map it.

---

## 9. Forms

- The form model is a separate **`class`** (`CheckoutModel`) with DataAnnotations, not the display record.
- `EditForm` + `DataAnnotationsValidator` + `ValidationMessage`.
- Disable the submit button while submitting (prevents double submit).
- Put submit logic in `OnValidSubmit`; don't hand-roll validation that DataAnnotations already covers.

---

## 10. Comments: when to write them, when NOT to

Principle: code says WHAT, comments say WHY. If you need a comment to explain what code does, first try renaming or extracting a method so the code explains itself.

### ✅ DO comment

- The reason behind a non-obvious decision:

  ```csharp
  // Loaded here because navigating /books/1 → /books/2 reuses the same instance,
  // so OnInitializedAsync does not run again.
  protected override async Task OnParametersSetAsync()
  {
      ...
  }
  ```

- Workarounds / framework or library limitations:

  ```csharp
  // MockAPI returns Price as a string, so it has to be parsed manually.
  ```

- Business rules that can't be inferred from the code:

  ```csharp
  // Free shipping for orders from $50 (store policy).
  private const decimal FreeShippingThreshold = 50m;
  ```

- Regexes, algorithms, formulas that are hard to read: state the meaning, don't translate each token.
- TODOs with a clear reason: `// TODO: Switch to server-side paging once the API supports it.`

### ❌ DON'T comment

```csharp
// ❌ Restates the code
// Increase quantity by 1
item.Quantity++;

// ❌ Comment instead of a good name
// Filtered list of books
private List<Book> _list = [];          // → rename to _filteredBooks, drop the comment

// ❌ XML doc for the obvious
/// <summary>
/// The title of the book.
/// </summary>
public string Title { get; set; } = "";

/// <summary>
/// Constructor.
/// </summary>
public CartState() { }

// ❌ Commented-out code: delete it, git keeps the history
// var oldTotal = _items.Sum(i => i.Price);

// ❌ Banners and decorative lines
// ==================== PROPERTIES ====================

// ❌ Author, dates, changelog (git has this)
// Created by ... on 18/12/2026

// ❌ Closing-brace markers
} // end foreach
```

- **No `#region`** to hide long code; split long code into methods/components instead.
- No personal names and no mention of AI tools in comments, TODOs or commit messages.

### XML doc `///`: only when it adds real value

Write `///` only for APIs other people will consume, and only when it adds information the name doesn't already give:

- Parameters of shared components (`Components/Shared`): IntelliSense shows it to whoever uses the component.
- Service interface methods whose behavior isn't obvious (when it returns `null`, which exceptions it throws, units).

```csharp
// ✅ Adds information the name can't convey
/// <summary>Returns <c>null</c> when the book is not found; does not throw.</summary>
Task<Book?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

/// <summary>Content rendered in the modal body. The close button is always rendered.</summary>
[Parameter]
public RenderFragment? ChildContent { get; set; }
```

Don't write `///` on private fields, page components, members whose names are already clear, or any variable just to "look nice". A `///` that adds nothing is noise, and it drifts out of date when the code changes but the comment doesn't.

### Comments in `.razor`

- Use `@* ... *@`, not `<!-- -->`: Razor code inside `<!-- -->` (`@expr`, components) is still compiled, while `@* *@` is ignored entirely.
- The same rules apply: markup rarely needs comments when component and variable names are clear.

### Comment language

- Default: English comments, consistent across the project (follow the team if it uses another language). Identifiers (variables, methods, classes) are always English.
- UI text (labels, buttons, messages, sample data) is English in this project; money is shown in USD with the `en-US` culture.

---

## 11. Formatting

- 4-space indent, no tabs. Lines under ~120 characters.
- `{` on a new line (C# standard); always use braces, even for one-line `if`s.
- One blank line between members; never multiple consecutive blank lines.
- Long parameter lists: one parameter per line.
- Keep an `.editorconfig` at the repo root so the IDE enforces it; run `dotnet format` before committing.
- Elements with many attributes: one attribute per line.

  ```razor
  <BookCard @key="book.Id"
            Book="book"
            OnAddToCart="AddToCart" />
  ```

---

## 12. Git & commits

- Small commits; every commit builds.
- Message: `Step N - <summary>` when following PLAN.md; otherwise a short imperative sentence: `Add cart badge to NavMenu`.
- Never commit `bin/`, `obj/`, personal IDE files or secrets.
- No personal names and no mention of AI tools in commit messages.

---

## 13. Common anti-patterns

| ❌ Anti-pattern | ✅ Instead |
|---|---|
| Reassigning a `[Parameter]` in the child | Copy to a private field / notify the parent via `EventCallback` |
| Subscribing without unsubscribing | `@implements IDisposable` + unsubscribe |
| Loading route-param data in `OnInitializedAsync` | `OnParametersSetAsync` |
| Calling JS in `OnInitializedAsync` | `OnAfterRenderAsync(firstRender)` |
| Unconditional `StateHasChanged()` in `OnAfterRender` | Only when something actually changed |
| `async void` handler | `async Task` |
| `.Result` / `.Wait()` | `await` |
| `HttpClient` directly in a component | Through a service + interface |
| Public mutable `List<T>` in state | `IReadOnlyList<T>` + mutation methods |
| `@foreach` without `@key` | `@key="item.Id"` |
| Long logic/LINQ in markup | Property / method in `@code` |
| `Action` for child → parent callbacks | `EventCallback` |
| JS functions on `window` | JS module + `IJSObjectReference` |
| `double` for money | `decimal` |
| `///` on every property | Only when it adds real information |

---

## 14. Review checklist

When reviewing Blazor code, go through this list and report by level: Must fix / Should fix / Suggestion.

Feedback format: one item per finding: `file:line`, level, what is wrong, why (cite the section, e.g. §6), and a minimal fix (a few lines, not a rewrite). List Must fix first. With more than ~10 findings, report the most important ones and summarize the rest. End with one or two things done well. When the learner seems unsure of a concept, explain it briefly instead of only stating the rule.

- [ ] `dotnet build` with no errors and no warnings.
- [ ] Folder structure and namespaces follow section 1.
- [ ] Naming follows section 2; no cryptic abbreviations.
- [ ] Pages and components are separated correctly; reusable components don't depend on features.
- [ ] No reassigned `[Parameter]`; `EventCallback` used; `[EditorRequired]` where needed.
- [ ] `@foreach` has `@key`; no long logic in markup.
- [ ] Loading / error / empty states handled.
- [ ] Lifecycle methods used correctly (section 6); no early JS calls.
- [ ] Every subscription / JS reference / timer / CTS is disposed.
- [ ] Services behind interfaces; components don't use `HttpClient` / `IJSRuntime` ad hoc.
- [ ] No `async void`, no `.Result`.
- [ ] Comments explain "why" only; no noise, no commented-out code, no pointless `///`.
- [ ] No secrets, no hardcoded URLs.
- [ ] Accessible markup: `<button>` not `<div @onclick>`, labels on inputs, `alt` on images.
- [ ] `ILogger` instead of `Console.WriteLine`; caught exceptions are logged.
- [ ] Logic-heavy components/services have tests (xUnit; bUnit for components) once a test project exists.
- [ ] No personal names or mentions of AI in code, comments or commits.
