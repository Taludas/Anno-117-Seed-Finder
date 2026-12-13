using System.Windows.Controls;

// Minimum mountain or river slots an island filter asks of an island: 0 = any, Max = the most this island can have with the
// resource deposit setting (so it differs from island to island), N = at least N.
internal static class SlotDemand
{
 public const int Any=0,Max=-1;

 public static bool Meets(int actual,int demand,int maximum)=>demand==Max?actual>=maximum:actual>=demand;

 public static bool Meets(string island,RegionKind region,SiteCounts sites,int mountain,int river,SlotSetting deposits)
 {
  if(mountain==Any&&river==Any)return true;
  var maximum=mountain==Max||river==Max?SiteActivation.Maximum(island,region==RegionKind.Albion,deposits):default;
  return Meets(sites.Mountain,mountain,maximum.Mountain)&&Meets(sites.River,river,maximum.River);
 }

 // A slot choice: any, max, at least from..to. The item tag holds the demand.
 public static ComboBox Box(int from,int to)
 {
  var box=new ComboBox{Width=92};
  box.Items.Add(new ComboBoxItem{Tag=Any});box.Items.Add(new ComboBoxItem{Tag=Max});
  for(var count=from;count<=to;count++)box.Items.Add(new ComboBoxItem{Tag=count});
  box.SelectedIndex=0;Relabel(box);return box;
 }
 public static void Fill(ComboBox box,int from,int to)
 {
  var current=Value(box);
  box.Items.Clear();box.Items.Add(new ComboBoxItem{Tag=Any});box.Items.Add(new ComboBoxItem{Tag=Max});
  for(var count=from;count<=to;count++)box.Items.Add(new ComboBoxItem{Tag=count});
  Select(box,current);Relabel(box);
 }
 // maximum: the number "max" stands for when the box belongs to one island, 0 when it differs from island to island.
 public static void Relabel(ComboBox box,int maximum=0)
 {
  foreach(ComboBoxItem item in box.Items)
  {
   var value=(int)item.Tag;
   item.Content=value==Any?Localization.Instance["SlotsAny"]:value==Max?maximum>0?Localization.Instance.Format("SlotsMaxFormat",maximum):Localization.Instance["SlotsMax"]:$"≥ {value}";
  }
  box.ToolTip=Localization.Instance["SlotsTooltip"];
 }
 public static int Value(ComboBox box)=>(box.SelectedItem as ComboBoxItem)?.Tag is int value?value:Any;
 // false when the box does not offer the value (it then stays on "any").
 public static bool Select(ComboBox box,int value)
 {
  var item=box.Items.OfType<ComboBoxItem>().FirstOrDefault(x=>(int)x.Tag==value);
  if(item is null){if(box.Items.Count>0)box.SelectedIndex=0;return false;}
  box.SelectedItem=item;return true;
 }
}
