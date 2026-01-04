using M3.Dal.Entity;
using M3.Dal.Harness;
using System.Windows;

namespace M3.Rendering.Tools
{
  public class BTN_EntityRemove : BTN_Entity
  {
    public BTN_EntityRemove(DalEntity anEntity, RoutedEventHandler aRemoveHandler) : base(anEntity, aRemoveHandler, "Remove")
    {
    }

    protected override void Entity_Click(object sender, RoutedEventArgs e)
    {
      using (DalHarness harness = new DalHarness())
      {
        harness.Delete(Entity);
        base.Entity_Click(sender, e);
      }
    }
  }
}
