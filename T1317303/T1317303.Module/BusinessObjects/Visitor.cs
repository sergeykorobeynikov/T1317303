using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace T1317303.Module.BusinessObjects
{
    [DefaultClassOptions]
    public class Visitor : BaseObject
    {
        [MaxLength(255)]
        public virtual string Name { get; set; }

        public virtual IList<VisitorEvent> Events { get; set; } = new ObservableCollection<VisitorEvent>();
    }
}
