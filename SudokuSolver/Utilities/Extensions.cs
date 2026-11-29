namespace SudokuSolver.Utilities;

internal static class Extensions
{
    public static bool IsEmpty(this RectInt32 rect)
    {
        Debug.Assert(rect.Height >= 0 && rect.Width >= 0);
        return rect.Height <= 0 || rect.Width <= 0;
    }

    public static Int32 Bottom(this RectInt32 rect)
    {
        Debug.Assert(rect.Height >= 0);
        return rect.Y + Math.Max(rect.Height, 0);
    }

    public static Int32 Right(this RectInt32 rect)
    {
        Debug.Assert(rect.Width >= 0);
        return rect.X + Math.Max(rect.Width, 0);
    }

    public static PointInt32 TopLeft(this RectInt32 rect)
    {
        return new PointInt32(rect.X, rect.Y);
    }

    // intersection algorithm from https://stackoverflow.com/a/306332
    // the trick is not to detect an intersection, but to prove that they cannot

    public static bool Intersects(this RectInt32 a, RectInt32 b)
    {
        return !a.DoesNotIntersect(b);
    }

    public static bool DoesNotIntersect(this RectInt32 a, RectInt32 b)
    {
        return a.X >= b.Right() || a.Right() <= b.X || a.Y >= b.Bottom() || a.Bottom() <= b.Y;
    }

    public static string ToDebugString(this RectInt32 rect)
    {
        return $"X: {rect.X} Y: {rect.Y} Width: {rect.Width}, Height: {rect.Height}";
    }

    public static PointInt32 Offset(this PointInt32 a, int offset)
    {
        return new PointInt32(a.X + offset, a.Y + offset);
    }

    public static DependencyObject? FindChild(this DependencyObject parent, Type type, string? name = null)
    {
        Stack<DependencyObject> stack = new(16);
        stack.Push(parent);

        while (stack.Count > 0)
        {
            DependencyObject node = stack.Pop();
            int count = VisualTreeHelper.GetChildrenCount(node);

            for (int index = 0; index < count; index++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(node, index);

                if ((child.GetType() == type) &&
                    ((name is null) || ((child is FrameworkElement fe) && string.Equals(fe.Name, name))))
                {
                    return child;
                }

                stack.Push(child);
            }
        }

        return null;
    }
}
