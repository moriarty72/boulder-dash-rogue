using System;

public static class LevelMaps
{
    private static string[] maps = [
        """
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        WX....d.....P..........................W
        W......................................W
        W......................................W
        W......................................W
        W......................................W
        W......................................W
        W......................................W
        W......................................W
        W......................................W
        W......................................W
        W......................................W
        W......................................W
        W......................................W
        W......................................W
        W......................................W
        W......................................W
        W......................................W
        W......................................W
        W......................................W
        W......................................W
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        """,
        """
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        W...... ..d.r .....r.r....... ....r....W
        W.rXr...... .........rd..r.... ..... ..W
        W.......... ..r.....r.r..r........r....W
        Wr.rr.........r......r..r....r...r.....W
        Wr. r......... r..r........r......r.rr.W
        W... ..r........r.....r. r........r.rr.W
        Wwwwwwwwwwwwwwwwwwwwwwwwwwwwwww...r..r.W
        W. ...r..d. ..r.r..........d.rd...... .W
        W..d.....r..... ........rr r..r....r...W
        W...r..r.r..............r .r..r........W
        W.r.....r........rrr.......r.. .d....r.W
        W.d.. ..r.  .....r.rd..d....r...r..d. .W
        W. r..............r r..r........d.....rW
        W........wwwwwwwwwwwwwwwwwwwwwwwwwwwwwwW
        W r.........r...d....r.....r...r.......W
        W r......... r..r........r......r.rr..PW
        W. ..r........r.....r.  ....d...r.rr...W
        W....rd..r........r......r.rd......r...W
        W... ..r. ..r.rr.........r.rd...... ..rW
        W.d.... ..... ......... .r..r....r...r.W
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        """,
        """
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        W.r..r..w.r...d.w... .r.wr......w..rr..W
        W.......w......rwrr. ...w ..d...w....r.W
        W                                      W
        Wd......w.r....rw.r. .. w..r..d.w..r.r.W
        W.......w.r....rw.r. r..w.....r.w... ..W
        Wwwwwwwwwwwwwwwwwwww wwwwwwwwwwwwwwwwwwW
        W....rr.w..r....w... ..rw....r..w.....rW
        W.......w.. ....w... ...w....r. w.....rW
        W                                      W
        Wr..r...w....r..w..r ...w......dwr.....W
        Wr....r.w..r..r.w... . rw.......wr...r.W
        W.r.....w...r...w... . rw.......w r..r.W
        Wwwwwwwwwwwwwwwwwwww wwwwwwwwwwwwwwwwwwW
        Wr.  q..w....r.rw... ...w.rd..r.w......W
        W.....r.wr......w..d ...w ..r...w.r.rr.W
        W                                      W
        Wd.. .r.wr....r.w.r. ..rw.r.r...w......W
        W.....r.wr..d...w... r..w..r....w...rr W
        W.d... rw..r....w.Xd r..w. .....w...rr W
        W.r.... w.. ..r.w.P. ...w....r.rw.... .W
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        """,
        """
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        Wr.ww.wrr.w...rwr..r....w...r.....rw.d.W
        W..Xw.d.r.w...www..w.r....r..r.r...w.wrW
        W....w..rd..r....w.....r.wwr.......w.wwW
        Wd.w..wrwr..r....w...r......r.rr......wW
        Wr.w...w..r.ww..r.wwd.......r.rr......wW
        Wrr..r....w...r......r.rr......r..dww..W
        W..r.ww..r.rr...w....r.rr......w..r.w.rW
        W..w...d......d.r..wwr..r.w.wr..wr..d.rW
        Wr.r....w.ww..d.r..wwr..r..d.w...w..r.wW
        W.r.ww.....rrwr..d.w.wr..wr...wr..d.r..W
        Ww.ww......rrwr..r.w.ww...w..r.ww..r.wwW
        W.w.r.r.w...wwr..r....w...r.....ww.r.wwW
        W.w.r.r.w.d.w.wr..wr....r..r.rr....w...W
        Ww..wrwr..r....w...d...w.rw......w.ww.dW
        Ww...wwr..w.d...wr..r.r...r.wr......w..W
        Ww.d....r.ww..r.wwr.......r.wr......w..W
        W..r....w...r......r.rr......w..r.w...wW
        Wr.ww..r.ww...w....r.rr......w..rd..r..W
        Ww...r......r.rd......r...ww..wr..d.w..W
        Wrr...w.....r.rd......w..r.wd.d.rw.r..PW
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        """,
        """
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        WX.....r....................r........r.W
        W.....r..............r.................W
        W........r..r..........................W
        Wr.....................................W
        W...................r..................W
        W.r.....................r.........r....W
        W..r.....r...........r..r.............rW
        W......r......r.....................r..W
        W.......  B ..r.  B ....  B ....  B ...W
        W.......    ..r.    ....    ....    r..W
        W......................................W
        W...r..............................r...W
        W...r.....r............................W
        W......r...........r..................rW
        W...........r.......r..................W
        W..r..............r....................W
        W.....................r.........r......W
        W................................r..r..W
        W....r......r.rr..................r....W
        W...........r.rr.........r..r.r.......PW
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        """,
        """
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        WX.....................................W
        W......................................W
        W......................................W
        W......................................W
        W......................................W
        W......................................W
        W......................................W
        W.......  q.....  q.....  q.....  q....W
        W.......   .....   .....   .....   ....W
        W....... d ..... d ..... d ..... d ....W
        W......................................W
        W......................................W
        W......................................W
        W.......  q.....  q.....  q.....  q....W
        W.......   .....   .....   .....   ....W
        W....... d ..... d ..... d ..... d ....W
        W......................................W
        W......................................W
        W......................................W
        W.....................................PW
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        """,
        """
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        Wwwwwwwwww....r.r..r........r.wwwwwwwwwW
        W         ...........r....r...         W
        W  dq     ..r..........r...r..     qd  W
        Wwwwwwwwww..r........r......r.wwwwwwwwwW
        W         ......r...r.......r.         W
        W  dq     ....r......r.rr.....     qd  W
        Wwwwwwwwww.rr........r.rr.....wwwwwwwwwW
        W         ....r.r....r..r.....         W
        W  dq     ....r.r....r..r..r..     qd  W
        Wwwwwwwwww.rr.r..r....r...r...wwwwwwwwwW
        W         .rr.r..r............         W
        W  dq     ....r..r........r...     qd  W
        Wwwwwwwwww.....r...r....r..r..wwwwwwwwwW
        W....r.r..r........r.....r............rW
        W......r....r....r..r.r...r..r.........W
        W..r....r.....r...r.......r..r.........W
        W..r........r......r.rr.........r......W
        Wr.X...r...........r.rr.........rr..r.PW
        W....r......r.rr......r........r..r....W
        Wrr.........r.rr.........r..r.r.r..r...W
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        """,
        """
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        W. .. .rr..... ..r. X.... rr r..r. .  .W
        W ..r. .. .  .... .r.r. ...  r..r.d.. .W
        Wr.....  .q.  ... .r.r. ... wwwwwwwwwwwW
        W.r.d... .  ...... ..rr..r.... . ... . W
        Wwwwwwwwwwwww.r. ..   r.. .... ...r....W
        Wr. r...... ..r. ... ..r.  ..r.  q.....W
        Wr. r...... .. r..r.... ...r......r.rrPW
        W... ..r  ... ..r.  ..r.  ... ....r.rr.W
        W... ..r. .r.... ...q......r.r..  r..r.W
        W  .. r.... ..r.r.... .  .......  d.. .W
        W. ... .. .  .. .  .....rr r..r. . r.. W
        W.. d..r.r.... .  ......r  r..r. .  ...W
        W.r.  ..r.  ... .r.r. ...  r.. .... ...W
        W....  .r.  ... .r.r. .r. . r.. r.... .W
        W.  .... ....  .. r r..r.... ...r... .rW
        W..... .  .rr. ...  r.. .r... r..r.r...W
        W r...... ..r. .r.... .  ..r.  r.......W
        W r...... .. r..r.... ...r......r.rr...W
        W. ..r. ... ..r.  .aa.  ... ....r.rr...W
        W. .drq..r.... ...r......r.rq.....dr...W
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW        
        """,
        """
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        W . rP. . .. ..r. ..X ..r.  ..r. r... .W
        W.r.rr...... ..r...r.... ...r.....dr.r.W
        W r..r...  ...r..r. ..r.r...wwwwwwwwwwwW
        W...d ..r. q.....r..... ........rr r..rW
        Wwwwwwwwwwwww..r.r.... .  ......r  r..rW
        W.  ... ..r.  ..r.  .... rrr.....  r.. W
        W... r... q.. ..r.  .....r.rr..r. . r..W
        W..r. ..r. r.... ..... ...r r..r.... ..W
        W.....r ...... .  qrr. ...  r.. .r....rW
        Wr.r... . r...... ..r...r....r....dr.  W
        W......r. r......... r..r...wwwwwwwwwwwW
        W.rr...... ..r. ... ..r.  ..r.  ... r..W
        Wwwwwwwwwwwwwr........ ...r......r.rr..W
        W..r...  ...d..r. ..r.rr.........r.rr..W
        W.. ..r. .r...mmmmmmmm.........  r..r..W
        Wr.. r....r..r r...d .. .......  r..r..W
        W ... ..r. ...r.  .....rrrr..r. . r.. rW
        W. r..q.r.... .  ......rr r..r...  ...rW
        Wr.  ..r.  .....r.r. ...  r..r.... ...rW
        W...  .r.r .....r.r.....   .. .r....r..W
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        """,
        """
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        Wdddrrddrddr.rrrrdrdd.ddrddrddddrrdrdrrW
        Wdrrdddrrrdrddrrrrrrdrrd.drdrrrrdrddrrdW
        Wddrrrrrrrdrddrr.rrrdrrdddrdr.rrdrrrddrW
        Wrrdrddrrrrrrdrrddd..ddrrdrddrrdrdd.rrdW
        Wrrdrddrrrrrrdrrd.drdrrrrdrdrdrrddrrdrdW
        Wdddrrdrd.ddrrddrrdddrrdrdrrr.drddrrdrdW
        Wrrrrrdrrdddd..rrrdrdd.rdrddr.rrddddddrW
        Wdrddwwwwwww.wwwwwdrrrrdrwwwwww.wwwwwwrW
        Wd.dd             rddrrrd             rW
        Wdrdr  XP         rddrrrd             rW
        Wdrrd             r.rrddr             rW
        Wdrrd             ddddrdr             dW
        Wrddd             drrd.dr             dW
        Wrrrr             drrddrr             rW
        Wdrdd             .rdrrdr             rW
        Wdrdd            wwwwwwwww            rW
        Wrrrd                                 rW
        Wrrrd             dd.rdrd             rW
        Wddrr             rrrdrdd             rW
        Wdd..wwwwwwwwwwwwwdrrrdddwwwwwwwwwwwwwdW
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        """
    ];

    private static LevelSettings[] settings = [
        new () {amoebaGrowTime = 10, caveTime = 150, diamondExtraPoints = 15, diamondPoints = 10, diamondsNeeded = 1},
        new () {amoebaGrowTime = 10, caveTime = 150, diamondExtraPoints = 15, diamondPoints = 10, diamondsNeeded = 12},
        new () {amoebaGrowTime = 10, caveTime = 150, diamondExtraPoints = 50, diamondPoints = 20, diamondsNeeded = 10},
        new () {amoebaGrowTime = 10, caveTime = 150, diamondExtraPoints = 15, diamondPoints = 15, diamondsNeeded = 24},
        new () {amoebaGrowTime = 10, caveTime = 120, diamondExtraPoints = 20, diamondPoints = 5, diamondsNeeded = 36},
        new () {amoebaGrowTime = 10, caveTime = 150, diamondExtraPoints = 90, diamondPoints = 50, diamondsNeeded = 4},
        new () {amoebaGrowTime = 10, caveTime = 150, diamondExtraPoints = 60, diamondPoints = 40, diamondsNeeded = 4},
        new () {amoebaGrowTime = 10, caveTime = 120, diamondExtraPoints = 20, diamondPoints = 10, diamondsNeeded = 15},
        new () {amoebaGrowTime = 10, caveTime = 120, diamondExtraPoints = 20, diamondPoints = 10, diamondsNeeded = 10},
        new () {amoebaGrowTime = 10, caveTime = 150, diamondExtraPoints = 10, diamondPoints = 5, diamondsNeeded = 75},
        new () {amoebaGrowTime = 10, caveTime = 150, diamondExtraPoints = 60, diamondPoints = 25, diamondsNeeded = 12}
    ];

    public static string GetLevelMap(int level)
    {
        return maps[level].Replace("\r", "").Replace("\n", "");
    }

    public static LevelSettings GetLevelSettings(int level)
    {
        return settings[level];
    }

    public static LevelSettings GenerateSettings(Random rnd)
    {
        return null;
    }
}