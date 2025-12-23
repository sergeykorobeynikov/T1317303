using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace T1317303.Module.BusinessObjects
{
    [DefaultClassOptions]
    [XafDefaultProperty(nameof(Synopsis))]
    public class VisitorEvent : BaseObject
    {
        [Browsable(false)]
        public virtual Guid? VisitorId { get; set; }
        public virtual Visitor Visitor { get; set; }

        public virtual DateTime? EventDate { get; set; }

        [MaxLength(255)]
        public virtual string Synopsis { get; set; }
    }
}
