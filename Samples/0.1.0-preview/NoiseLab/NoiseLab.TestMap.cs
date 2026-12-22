using UnityEngine;

// The map the app opens with. Each batch puts its own test here, so that the editor and the phone
// open on what has to be looked at, with every module of the engine on.
//
// - A map set as default on a device (Code > Set as default) wins, but only until a build brings
//   another test: then it goes to the saved maps and the new test opens.
// - The values of the component in the scene are only used if this code cannot be read.
public partial class NoiseLab
{
    const string TestName = "PL-14, rock shelters (aleros): Map > View > Open 305 m, which opens on foot and with signs. A dry valley at 16° south; the walker starts under a shelter, at the foot of the rock. Shelters 0.5: about one stretch of the foot of the rock in ten goes on under it, 2.4 to 9.5 m deep. From above, the grey of the rock; near the walker, the floor in shade and a light line where the rock ends. The line at the foot says «under a rock shelter». Follow the edge of the rock to find others. The Height row mixes five ways of showing the height: Lines, Tint, Levels, Shade, Text; it opens with Levels and Text. Heat shows what one feels, and Hour moves the sun and brings the night; by the sea, Moon and Tides uncover the shore; Fire and Lava put one by you to try it. Adventure: you appear somewhere on the planet and live until you die. Log writes down what happens and Mark points at the moment when something looks odd.";
    const string TestCode =
        "NL1;t=simplex/simplex;s=88775;f=8;o=1;l=2;g=0.5;w=%71;x=6.388;y=-1.911;pal=mapa;b=50,30,20/4,30,30,16,12,8;q=w;h=s;" +
        "n1=simplex/perlin,0.15,4,2,0.5;n2=simplex/perlin,3,3,2,0.5;n3=simplex/perlin,8,4,2,0.5;" +
        "c=-1:-1,0:-1,0.1:-0.3,0.2:0.25,0.5:0.4,1:0.7/-1:1,-0.2:0.6,0.3:0.15,1:0.05/-1:-0.3,-0.3:-0.05,0.2:0.1,0.6:0.45,1:0.6;" +
        "k=z;n4=simplex/perlin,2,4,2,0.5;n5=simplex/perlin,3,4,2,0.5;cl=0.8,0.5,0.5,0.1,0.05,0.7,0.17,0.3,0.5,10,1.5,0.5,0.5;" +
        "wd=300,0.6,0.6,0.01,0.05;wf=0.5,200;pl=1;oc=0.25,1.56,0.5;rv=500,0.5,0.03,1,1;er=0.98,0.7,0.7,0.5,0,0.5;sr=0.03;dl=0.8;wv=1;ch=1;sd=0.6;mo=0.5;me=0.6;gu=0.7;gd=0.5;cv=0.5;as=0.75;wl=0.5;fg=0.5;ro=0.5;xf=-932,751;sh=1;" +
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
