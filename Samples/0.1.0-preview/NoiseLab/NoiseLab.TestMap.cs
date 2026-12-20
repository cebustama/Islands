using UnityEngine;

// The map the app opens with. Each batch puts its own test here, so that the editor and the phone
// open on what has to be looked at, with every module of the engine on.
//
// - A map set as default on a device (Code > Set as default) wins, but only until a build brings
//   another test: then it goes to the saved maps and the new test opens.
// - The values of the component in the scene are only used if this code cannot be read.
public partial class NoiseLab
{
    const string TestName = "PL-14 the forms Chile asks for, Colour: Ground in the 1.2 km picture (Map > View > Open 1.2 km), with Cover at 0.5. Here, high dry land at 16° north: tussocks (straw) on the scrub and cushions (bright green) on the wet meadow. Llareta on sunny rock: View x -1.684, View y -1.848. Cushions on a bog: -12.496, -6.168. Bamboo under a rainy forest: -4.277, -6.699. Bands of tillandsia in the fog: 5.301, -3.160. Swamp forest on a marsh, at 4.9 km: -14.941, -7.355. Nalca on a steep wet slope: -4.363, -6.605. Or Run battery (chile-forms).";
    const string TestCode =
        "NL1;t=simplex/simplex;s=88775;f=8;o=1;l=2;g=0.5;w=%71;x=-1.871;y=0.949;pal=mapa;b=50,30,20/4,30,30,16,12,8;q=w;h=s;" +
        "n1=simplex/perlin,0.15,4,2,0.5;n2=simplex/perlin,3,3,2,0.5;n3=simplex/perlin,8,4,2,0.5;" +
        "c=-1:-1,0:-1,0.1:-0.3,0.2:0.25,0.5:0.4,1:0.7/-1:1,-0.2:0.6,0.3:0.15,1:0.05/-1:-0.3,-0.3:-0.05,0.2:0.1,0.6:0.45,1:0.6;" +
        "k=z;n4=simplex/perlin,2,4,2,0.5;n5=simplex/perlin,3,4,2,0.5;cl=0.8,0.5,0.5,0.1,0.05,0.7,0.17,0.3,0.5,10,1.5,0.5,0.5;" +
        "wd=300,0.6,0.6,0.01,0.05;wf=0.5,200;pl=1;oc=0.25,1.56,0.5;rv=500,0.5,0.03,1,1;er=0.98,0.7,0.7,0.5,0,0.5;sr=0.03;dl=0.8;wv=1;ch=1;sd=0.6;mo=0.5;me=0.6;gu=0.7;gd=0.5;cv=0.5;as=0.75;wl=0.5;fg=0.5;sh=1;" +
        "ov=rivers:1;v=2:relief,waves";

    const BigColour TestColour = BigColour.Ground; // what the pictures of other scales show at first: what this test is about

    const string DefaultKey = "NoiseLab.defaultCode";
    const string DefaultTestKey = "NoiseLab.defaultTest"; // the test there was when the default was set

    void OpenFirstMap()
    {
        bigColour = TestColour;
        string own = PlayerPrefs.GetString(DefaultKey, "");
        if (own.Length > 0 && PlayerPrefs.GetString(DefaultTestKey, "") == TestCode)
        {
            if (ApplyCode(own) == null) return;
            ClearDefault(); // unreadable: forget it
        }
        else if (own.Length > 0)
        {
            ReadSaved();
            string name = $"Default before {TestName}";
            saved.RemoveAll(e => e.name == name);
            saved.Add((name, own));
            WriteSaved();
            ClearDefault();
        }
        OpenTestMap();
    }

    void OpenTestMap()
    {
        bigColour = TestColour;
        string error = ApplyCode(TestCode);
        codeStatus = CodeStatus($"Test map: {TestName}.", error == null ? null : "Test map: " + error);
    }

    void SetDefault()
    {
        PlayerPrefs.SetString(DefaultKey, BuildCode());
        PlayerPrefs.SetString(DefaultTestKey, TestCode);
        PlayerPrefs.Save();
    }

    void ClearDefault()
    {
        PlayerPrefs.DeleteKey(DefaultKey);
        PlayerPrefs.DeleteKey(DefaultTestKey);
        PlayerPrefs.Save();
    }
}
