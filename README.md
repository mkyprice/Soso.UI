# Soso.UI

## Introduction
Soso.UI is mainly a code first animation library. However, I do plan to add all sorts
of utilities in the future. 

## Usage
### Soso.UI.Animation
Use it as an extension for your transforms, canvas groups and layout elements:
```csharp
using Soso.UI.Animation;
using Soso.UI.Core.Types;

transform.AnimateLocalScale(Vector3.one, 0.25f, EASING.EaseOutBounce);
canvasGroup.AnimateFade(1f, 0.25f, EASING.EaseOutQuad);
rectTransform.AnimateAnchorPosition(new Vector2(0, 100), 0.5f, EASING.EaseOutBack);
```

#### Awaiting
Animations can be awaited in an async method:
```csharp
await transform.AnimateLocalScale(Vector3.one, 0.25f, EASING.Cubic).GetAwaiter();
```
Or wait for several at once:
```csharp
using Soso.UI.Core.Engine;

await SosoAwaitable.RunAwaitablesAsync(
    transform.AnimateLocalScale(Vector3.one, 0.25f),
    canvasGroup.AnimateFade(1f, 0.25f, EASING.Lerp));
```

#### Chaining
`Then` plays one animation after another:
```csharp
transform.AnimateLocalScale(Vector3.one * 1.2f, 0.25f, EASING.EaseOutBack)
    .Then(transform.AnimateLocalScale(Vector3.one, 0.25f, EASING.Lerp))
    .OnFinished(() => Debug.Log("Done and it was so easy too"));
```
`Then` returns the animation you passed in, so awaiting a chain waits for its last step.

#### Cancelling
`Cancel` stops an animation and everything chained after it. Anything before it keeps playing,
so hold on to the first animation if you want to stop the whole chain:
```csharp
var first = canvasGroup.AnimateFade(1f, 0.25f, EASING.Lerp);
first.Then(canvasGroup.AnimateFade(0f, 0.25f, EASING.Lerp));

first.Cancel();
```
You can also pass a cancellation token when awaiting, which stops the whole chain:
```csharp
try
{
    await transform.AnimateLocalScale(Vector3.one, 0.25f)
        .Then(transform.AnimateLocalScale(Vector3.zero, 0.25f))
        .GetAwaiter(destroyCancellationToken);
}
catch (OperationCanceledException)
{
    // Stopped early
}
```
Cancelling leaves the property at its current value. If a target is destroyed, its animation and everything chained after it are canceled for you.

#### Time scale
Animations ignore `Time.timeScale`, so they keep playing while your game is paused.
Use `Scaled` to make it use ``Time.timeScale``
```csharp
transform.AnimateLocalScale(Vector3.one, 0.25f).Scaled();
```
This applies to a single animation, so call it on each step of a chain, before `Then` or `OnFinished`.

#### Without code
Add a `SosoRectTransformAnimator` or `SosoCanvasGroupAnimator` component to play animations when an object is enabled, hovered or pressed. A new animation replaces any that is already playing on the same property.

#### Custom animations
To animate something new, extend `TweenOp` and say how to read, write and lerp the value:
```csharp
public class GraphicColorOp : TweenOp<Graphic, Color>
{
    public GraphicColorOp(Graphic graphic, Color target, float durationSec, EASING easing) 
        : base(graphic, target, durationSec, easing)
    { }

    protected override Color Read() => Target.color;
    protected override void Write(Color value) => Target.color = value;
    protected override Color Lerp(Color from, Color to, float t) => Color.Lerp(from, to, t);
}
```
Use `LerpUnclamped` if you want the Back and Elastic easings to overshoot.

For anything that isn't a tween, extend `SosoOperation`, or implement `ISosoOperation`. If implementing `ISosoOperation`, you must use `SosoAwaitable`. Check out `SosoOperation`.

## Installation
Install via UPM by going to 'Package Manager' -> '+' -> 'Add package from git URL...' from the Unity Editor

#### Installing each package:
- '?path=core'
- '?path=animation'
- '?path=palette'

Example: 'https://github.com/mkyprice/Soso.UI.git?path={packageName}'
