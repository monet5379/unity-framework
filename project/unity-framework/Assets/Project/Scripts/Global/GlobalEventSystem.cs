namespace Monet5379
{
    public static class GlobalEvent
    {
        public static void Register(GlobalEventType type, GlobalCallback callback)
        {
            GlobalEventBus<GlobalEventType>.Register(type, callback);
        }

        public static void Unregister(GlobalEventType type, GlobalCallback callback)
        {
            GlobalEventBus<GlobalEventType>.Unregister(type, callback);
        }

        public static bool Send(GlobalEventType type)
        {
            return GlobalEventBus<GlobalEventType>.Send(type, typeof(GlobalCallback), null);
        }
    }

    public static class GlobalEvent<T>
    {
        public static void Register(GlobalEventType type, GlobalCallback<T> callback)
        {
            GlobalEventBus<GlobalEventType>.Register(type, callback);
        }

        public static void Unregister(GlobalEventType type, GlobalCallback<T> callback)
        {
            GlobalEventBus<GlobalEventType>.Unregister(type, callback);
        }

        public static bool Send(GlobalEventType type, T arg1)
        {
            return GlobalEventBus<GlobalEventType>.Send(type, typeof(GlobalCallback<T>), new object[] { arg1 });
        }
    }

    public static class GlobalEvent<T, U>
    {
        public static void Register(GlobalEventType type, GlobalCallback<T, U> callback)
        {
            GlobalEventBus<GlobalEventType>.Register(type, callback);
        }

        public static void Unregister(GlobalEventType type, GlobalCallback<T, U> callback)
        {
            GlobalEventBus<GlobalEventType>.Unregister(type, callback);
        }

        public static bool Send(GlobalEventType type, T arg1, U arg2)
        {
            return GlobalEventBus<GlobalEventType>.Send(type, typeof(GlobalCallback<T, U>), new object[] { arg1, arg2 });
        }
    }

    public static class GlobalEvent<T, U, V>
    {
        public static void Register(GlobalEventType type, GlobalCallback<T, U, V> callback)
        {
            GlobalEventBus<GlobalEventType>.Register(type, callback);
        }

        public static void Unregister(GlobalEventType type, GlobalCallback<T, U, V> callback)
        {
            GlobalEventBus<GlobalEventType>.Unregister(type, callback);
        }

        public static bool Send(GlobalEventType type, T arg1, U arg2, V arg3)
        {
            return GlobalEventBus<GlobalEventType>.Send(type, typeof(GlobalCallback<T, U, V>), new object[] { arg1, arg2, arg3 });
        }
    }

    public static class GlobalEvent<T, U, V, W>
    {
        public static void Register(GlobalEventType type, GlobalCallback<T, U, V, W> callback)
        {
            GlobalEventBus<GlobalEventType>.Register(type, callback);
        }

        public static void Unregister(GlobalEventType type, GlobalCallback<T, U, V, W> callback)
        {
            GlobalEventBus<GlobalEventType>.Unregister(type, callback);
        }

        public static bool Send(GlobalEventType type, T arg1, U arg2, V arg3, W arg4)
        {
            return GlobalEventBus<GlobalEventType>.Send(
                type,
                typeof(GlobalCallback<T, U, V, W>),
                new object[] { arg1, arg2, arg3, arg4 });
        }
    }
}
