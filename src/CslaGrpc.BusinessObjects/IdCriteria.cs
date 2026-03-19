using Csla.Core;
using Csla.Serialization.Mobile;

namespace CslaGrpc.BusinessObjects;

[Serializable]
public class IdCriteria : MobileObject
{
    public int Id { get; set; }

    public IdCriteria() { }

    public IdCriteria(int id)
    {
        Id = id;
    }

    protected override void OnGetState(SerializationInfo info, Csla.Core.StateMode mode)
    {
        base.OnGetState(info, mode);
        info.AddValue(nameof(Id), Id);
    }

    protected override void OnSetState(SerializationInfo info, Csla.Core.StateMode mode)
    {
        base.OnSetState(info, mode);
        Id = info.GetValue<int>(nameof(Id));
    }
}
