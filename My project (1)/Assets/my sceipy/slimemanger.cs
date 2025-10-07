
using System.Xml.Schema;

public class slimemanger: UnityEngine.MonoBehaviour
{
    slime Slime;
    int number;
  void Start()
  {
        Slime = new slime();
        new slime().hp = 101;
        new slime().hp = 102;
    }
}
