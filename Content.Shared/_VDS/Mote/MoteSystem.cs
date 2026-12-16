namespace Content.Shared._VDS.Mote;

public abstract class MoteSystem : EntitySystem
{
    public override void Initialize()
    {
        SubscribeLocalEvent<ComponentStartup>(OnComponentStartup);
        SubscribeLocalEvent<ComponentShutdown>(OnComponentShutdown);
    }

    private void OnComponentShutdown(ref ComponentShutdown args)
    {
        throw new NotImplementedException();
    }

    private void OnComponentStartup(ref ComponentStartup args)
    {
        throw new NotImplementedException();
    }

    public void EnableMote(EntityUid target, MoteComponent? mote = null)
    {
        mote = EnsureComp<MoteComponent>(target);
    }

    public void DisableMote(EntityUid target, MoteComponent? mote = null)
    {
        if (!Resolve(target, ref mote, false))
            return;
        RemComp<MoteComponent>(target);
    }
}
