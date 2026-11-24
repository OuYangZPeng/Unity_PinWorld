public interface IInitializable { void Initialize(); }
public interface ITickable { void Tick(); }
public interface ILateTickable { void LateTick(); }
public interface IFixedTickable { void FixedTick(); }
