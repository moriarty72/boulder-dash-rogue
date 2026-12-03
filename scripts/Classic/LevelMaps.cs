using System;

public static class LevelMaps
{
    /*
    private static string[] maps = [
        """
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        WX....d.....P..........................W
        W......................................W
        W......................................W
        W-.....................................W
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
    */

    private static string[] maps = [
            // Caverna A (difficolta 1, diamanti richiesti 12, tempo 150)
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
        // Caverna B (difficolta 1, diamanti richiesti 10, tempo 150)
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
        // Caverna C (difficolta 1, diamanti richiesti 24, tempo 150)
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
        Wr.ww..r.ww...w....r.rr......w..rd..r..P
        Ww...r......r.rd......r...ww..wr..d.w..W
        Wrr...w.....r.rd......w..r.wd.d.rw.r...W
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        """,
        // Caverna D (difficolta 1, diamanti richiesti 36, tempo 120)
        """
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        WX.....r....................r........r.W
        W.....r..............r.................W
        W........r..r..........................W
        Wr.....................................W
        W...................r..................W
        W.r.....................r.........r....W
        W..r.....r...........r..r.............rW
        W......r......r.r...................r..W
        W........ B...r.r B...... Br..... B....W
        W........  ...r..  ......  ......  .r..W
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
        // Caverna E (difficolta 1, diamanti richiesti 4, tempo 150)
        """
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        WX.....................................W
        W......................................W
        W......................................W
        W......................................W
        W......................................W
        W......................................W
        W......................................W
        W.......   .....   .....   .....   ....W
        W....... q ..... q ..... q ..... q ....W
        W....... d ..... d ..... d ..... d ....W
        W......................................W
        W......................................W
        W......................................W
        W.......   .....   .....   .....   ....W
        W....... q ..... q ..... q ..... q ....W
        W....... d ..... d ..... d ..... d ....W
        W......................................W
        W......................................W
        W......................................W
        W......................................P
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        """,
        // Caverna F (difficolta 1, diamanti richiesti 4, tempo 150)
        """
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        Wwwwwwwwww....r.r..r........r.wwwwwwwwwW
        Ww        ...........r....r..r        wW
        Ww dq     ..r..........r...r..     qd wW
        Wwwwwwwwww..r........r......r.wwwwwwwwwW
        Ww        r.....r...r.......r.        wW
        Ww dq     ....r......r.rr.....     qd wW
        Wwwwwwwwww.rr........r.rr.....wwwwwwwwwW
        Ww        ....r.r....r..r....r        wW
        Ww dq     ....r.r....r..r..r..     qd wW
        Wwwwwwwwww.rr.r..r....r...r...wwwwwwwwwW
        Ww        .rr.r..r...........r        wW
        Ww dq     ....r..r........r...     qd wW
        Wwwwwwwwwwr....r...r....r..r.rwwwwwwwwwW
        W....r.r..r........r.....r............rW
        W......r....r....r..r.r...r..r.........W
        W..r....r.....r...r.......r..r.........W
        W..r........r......r.rr.........r......W
        Wr.X...r...........r.rr.........rr..r.PW
        W....r......r.rr......r........r..r....W
        Wrr.........r.rr.........r..r.r.r..r...W
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        """,
        // Caverna G (difficolta 1, diamanti richiesti 15, tempo 120)
        """
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        W. .. .rr..... ..r. X.... rr r..r. .  .W
        W ..r. .. .  .... .r.r. ...  r..r.d.. .W
        Wr.....  .q.  ... .r.r. ... wwwwwwwwwwwW
        W.r.d... .  ...... ..rr..r.... . ... . W
        Wwwwwwwwwwwww.r. ..   r.. .... ...r....P
        Wr. r...... ..r. ... ..r.  ..r.  q.....W
        Wr. r...... .. r..r.... ...r......r.rr.W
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
        W. ..r. ... ..r.  .AA.  ... ....r.rr...W
        W. .drq..r.... ...r......r.rq.....dr...W
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        """,
        // Caverna H (difficolta 1, diamanti richiesti 10, tempo 120)
        """
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        W . r.. . .. ..r. ..X ..r.  ..r. r... .W
        W.r.rr...... ..r...r.... ...r.....dr.r.W
        P r..r...  ...r..r. ..r.r...wwwwwwwwwwwW
        W...d ..r. q.....r..... ........rr r..rW
        Wwwwwwwwwwwww..r.r.... .  ......r  r..rW
        W.  ... ..r.  ..r.  .... rrr.....  r.. W
        W... r... q.. ..r.  .....r.rr..r. . r..W
        W..r. ..r. r.... ..... ...r r..r.... ..W
        W.....r ...... .  qrr. ...  r.. .r....rW
        Wr.r... . r...... ..r...r....r....dr.  W
        W......r. r......... r..r...wwwwwwwwwwwW
        W.rr...... ..r. ... ..r.  ..r.  ... r..W
        Wwwwwwwwwwwwwrr..r.... ...r......r.rr..W
        W..r...  ...d..r. ..r.rr.........r.rr..W
        W.. ..r. .r...MMMMMMMM.........  r..r..W
        Wr.. r....r..r r...d .. .......  r..r..W
        W ... ..r. ...r.  .....rrrr..r. . r.. rW
        W. r..q.r.... .  ......rr r..r...  ...rW
        Wr.  ..r.  .....r.r. ...  r..r.... ...rW
        W...  .r.r .....r.r.....   .. .r....r..W
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        """,
        // Caverna I (difficolta 1, diamanti richiesti 75, tempo 150)
        """
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        Wdddrrddrddr.rrrrdrdd.ddrddrddddrrdrdrrW
        Wdrrdddrrrdrddrrrrrrdrrd.drdrrrrdrddrrdW
        Wddrrrrrrrdrddrr.rrrdrrdddrdr.rrdrrrddrW
        Wrrdrddrrrrrrdrrddd..ddrrdrddrrdrdd.rrdW
        Wrrdrddrrrrrrdrrd.drdrrrrdrdrdrrddrrdrdW
        Wdddrrdrd.ddrrddrrdddrrdrdrrr.drddrrdrdW
        Wrrrrrdrrdddd..rrrdrdd.rdrddr.rrddddddrW
        WdrddwwwwwwwdwwwwwdrrrrdrwwwwwwrwwwwwwrW
        Wd.ddw           wrddrrrdw           wrW
        Wdrdrw XP        wrddrrrdw           wrW
        Wdrrdw           wr.rrddrw           wrW
        Wdrrdw           wddddrdrw           wdW
        Wrdddw           wdrrd.drw           wdW
        Wrrrrw           wdrrddrrw           wrW
        Wdrddw           w.rdrrdrw           wrW
        Wdrddw           wwwwwwwww           wrW
        Wrrrdw                               wrW
        Wrrrdw           wdd.rdrdw           wrW
        Wddrrw           wrrrdrddw           wrW
        Wdd..wwwwwwwwwwwwwdrrrdddwwwwwwwwwwwwwdW
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        """,
        // Caverna J (difficolta 1, diamanti richiesti 12, tempo 150)
        """
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        W............X.........................W
        Wwwwwwwwwwwww wwwwwwww.................W
        Ww....d.............dw.................W
        Ww.w w.wwwwww wwwwww.w.................W
        Ww.wqw.wd.........dw.w.................W
        Ww.wqw.w.wwww wwww.w.w.................W
        Ww.wqw.w.wd.....dw.w.w.................W
        Ww.wqw.w.w.ww ww.w.w.w.................W
        Ww.wqw w w w   w w w w.................W
        Ww.wqwqwqwqwqqqwqwqwqw.................W
        Ww.wqw w w w   w w w w.................W
        Ww.wqw.w.w.wwwww.w.w.w.................W
        Ww.wqw.w.wd.....dw.w.w.................W
        Ww.wdw.w.wwwwwwwww.w.w.................W
        Ww.wdw.wd.........dw.w.................W
        Ww.wdw.wwwwwwwwwwwww.w.................W
        Ww.wdwd.............dw.................W
        Wwwwwwwwwwwwwwwwwwwwww.................W
        W......................................W
        W......................................P
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        """,
        // Caverna K (difficolta 1, diamanti richiesti 6, tempo 120)
        """
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        Wr.rd.rrr.w...drr..rw...d...r.w...dr.r.W
        W... .r.r.w...r r..rwr....r..rwr...r.rrW
        W.... ..rrw.r....r..w..r. rr..w....r.rrW
        Wr.r.. rrrw.r.... ..wr......r.wr......rW
        Wr. ...r..w.  ..r.rrw.......r.wr...... W
        Wrr..r....w...r.....wr.rr.....wr..r r..W
        W..r.rr..rwrr...r...wr.rr.....wr..r. .wW
        W..r...r..w...r.r..rwr..r. .rrw. r..qwrW
        Wr.r.wwwwwwwwwqwwwwwwwwwrwwwwwwwww..w. W
        W.r.  .....rrrr..r.r.rr..rr... r..rwr..W
        Wr.rr......rrrr..r. . r...r..r.rr.wr.rrW
        W. .r.r. ...rrr..r.... ...r.....rw.r.rrW
        W. .r.r. .r.wwwwwwwwwwwwwwwwwrr.w..r...W
        Wr.. rrr..r....r...r... .rr....w.r.rr.rW
        Wr...rrr..r.r... r..r.r...r.rrw.....r.PW
        W .r....r.  ..r.rrr.......r.rw...... ..W
        W..r.... ...r......r.rr.....wr..r.r...rW
        Wr.rr..r.rr...r....rXrr......r..rq..r..W
        Wr...r......r.rq......r... r.. r..rdr..W
        Wrr.d. .....r.rr......r..r. r.q.rr.r...W
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        """,
        // Caverna L (difficolta 1, diamanti richiesti 19, tempo 180)
        """
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        Wr. ...rr.....r.r..r........r.....r..d.W
        W.....d.r....... ....r....r..r.r... ..rW
        W.......rdw.r.w.. w...wr...r...q .. .. W
        Wdwwwwwwwwwww.w...w..rw.....r.r  ......W
        Wr........w...w.r.w d.w.....r.rr.......W
        Wrr..r....w...w...w..rwrr......r..d....W
        W..r.....rwrr.w...w..rwrr.........r...rW
        W.wwwwwwwwwww.w.r.w .rw.r....r.q r..d.rW
        Wr.r......w...w.r.w..rw.r..d...  ...r..W
        W.r.......wrr w..dw.. w...r....r..d.r..W
        W ........wrr w..rw...w... ..r.....r...W
        W.wwwwwwwwwwwwwwwrw...w...r..... ..r.  W
        W...r.r...w...wr..wr..w.r..r.rrq ......W
        W....r r..w...w...wd..w..r ....  .....dW
        W.... .r..w.d.w..rw.r.w...r. r.........W
        W.wwwwwwwwwww.w...w...w...r. r.........W
        W..r......w.r.w...wr.rw...... ..r......W
        Wr.X...r. w...w...wr.rw.........rd..r..W
        W....r....w.r.wd..w...w.... ...r..d. ..W
        Wrr.......w.r.wd..w...w..r..d.d.r..r...P
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        """,
        // Caverna M (difficolta 1, diamanti richiesti 50, tempo 160)
        """
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        Wr.....rr.P.....r.XrA.......r........r.W
        W.....r.r............r....r..r.r.......W
        W........r..r..............r...........W
        Wr.......r...........r......r..r.......W
        Wr........r.....r...r.......r..r.......W
        W.r..r........r......r.rr.........r....W
        W..r.....r...........r.rr.........r...rW
        W......r......r.r....r..r........r..r..W
        Wr.r..........r.r..........r...........W
        W..........rr.r..r....r...r....r..r.r..W
        W..........r..r..r...........r.....r...W
        W...r.r.......r...........r........r...W
        W...r.r...r....r...r.......r...........W
        W....r.r..r........r.....r............rW
        W......r....r....r..r.r......r.........W
        W..r.wwwwwwwwwwwwwwwwwwwwwwwwwwwwww....W
        W..r.BBBBBBBBBBBBBBBBBBBBBBBBBBBBBB....W
        Wr...rrrrrrrrrrrrrrrrrrrrrrrrrrrrrr.r..W
        W....r......r.rr......r...........r....W
        W.r.........r.rr.........r..r.r.r..r...W
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        """,
        // Caverna N (difficolta 1, diamanti richiesti 30, tempo 150)
        """
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        W..X...................................W
        W......................................W
        W......................................W
        W......................................W
        W.....................q.q.q.q.q.q......W
        W.....................r.r.r.r.r.r......W
        W......................................W
        W......................................W
        W..........B. . . . . .................W
        W.......... . . . . . .................W
        W.......... .B. . . . .................W
        W.......... . . . . . .................W
        W.......... . .B. . . .................W
        W.......... . . . . . .................W
        W.......... . . .B. . .................W
        W.......... . . . . . .................W
        W.......... . . . .B. .................W
        W.......... . . . . . .................P
        W.......... . . . . .B.................W
        W......................................W
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        """,
        // Caverna O (difficolta 1, diamanti richiesti 15, tempo 120)
        """
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        Wr.rr..  r..r..r.r..Xr..r.rr..r.rr...r.W
        W.w.rr......r..r...r....w...r......r.r.W
        Wrrw.r... r.. r..r.r..rwr.... .. ..r.rqW
        W...wr..r. q.....r. ..wr.  .....rrrr..rW
        W.rr.wrr... r..r.r...wr. r......rrrr..rW
        W. r..wr..r.r ..r.rrw... rrr. ...rrr..rW
        W...rr.w. q..r..r.rw.....r.rr..r.r.rr..W
        W..r.r..w.rr.... .w...r.. rrr..r....r..W
        W... .rr.w....r. wqrr. ...rrr..r.r... rW
        Wr.r...r.rw.....wr..r. .r....r.  ..r.rrW
        W......r.rrw...w. ..rr..r.... ...r.....W
        W.rr......r..r.r...r..r.r ..r.rr... r..W
        W.rr......r.MMM..r....r...r......r.rr..W
        W..r... r...r..r.r..r.rr... .....r.rr..W
        W..r..r. .r....r.....r.  ......rrr..r. W
        Wr.. r....r..r.r....r.  .......rrr..r..W
        Wr...r..r.  ..r.  .... rrrr..r.r.rr..rrW
        W. r..q r....r.rr......rrrr..r. .rr.. rW
        Wr.rr..r.rr... .r.r. ...rrr..r.... ...rW
        W...rr.r.rr... .r.r.P...r r..r.r....r..W
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        """,
        // Caverna P (difficolta 1, diamanti richiesti 12, tempo 150)
        """
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        WX..r..........r........r.....r..r.....W
        W.r.rr.........r...r........r......r.r.P
        W.r..r........r..r....r.r..........r.rrW
        W.......r..r.....r..............rr.r..rW
        W..r...r....r..r.r..............r..r..rW
        W.........r.....r........rrr.......r...W
        W....r....r.....r........r.rr..r....r..W
        W..r...MMMMMM..MMMMMM.....r.r..r.......W
        W.....rw....w..w..rrw.......r....r....rW
        Wr.r...w..r.w..w....w...r....r.....r...W
        W......w..r.w..w....wr..r........r.....W
        W.rr...w....wr.w....w.r.....r.......r..W
        W.rr...w....wrrw.r..w.....r......r.rr..W
        W..r...w....w..w....w.rr.........r.rr..W
        W.....rwwwwww..wwwwww............r..r..W
        Wr...r....r..r.r.................r..r..W
        W.......r.....r........rrrr..r....r...rW
        W..r..r.rq ......q ....rrq ..r...q ...rW
        Wr.....r.  .....r  ......  ..r...  ...rW
        W......r.r......r.r............r....r..W
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        """,
        // Caverna Q (difficolta 1, diamanti richiesti 6, tempo 10)
        """
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        W                  Ww w w w w w w w w w 
        W         r        Ww w w w w w w w w w 
        W  X      .        Ww w w w w w w w w w 
        W                  Ww w w w w w w w w w 
        W                  Ww w w w w w w w w w 
        W                  Ww w w w w w w w w w 
        W                  Ww w w w w w w w w w 
        W                  Ww w w w w w w w w w 
        W                  Ww w w w w w w w w w 
        W         B       PWw w w w w w w w w w 
        WWWWWWWWWWWWWWWWWWWWw w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        """,
        // Caverna R (difficolta 1, diamanti richiesti 16, tempo 15)
        """
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        Wrq...............rWw w w w w w w w w w 
        WXrq.............rPWw w w w w w w w w w 
        Wd.rq...........r.dWw w w w w w w w w w 
        Wrd.rq.........r.drWw w w w w w w w w w 
        W.rd.rq.......r.dr.Ww w w w w w w w w w 
        W..rd.rq.....r.dr..Ww w w w w w w w w w 
        W...rd.rq...r.dr...Ww w w w w w w w w w 
        W....rd.rq.r.dr....Ww w w w w w w w w w 
        W.....rd.rr.dr.....Ww w w w w w w w w w 
        W......rd..dr......Ww w w w w w w w w w 
        WWWWWWWWWWWWWWWWWWWWw w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        """,
        // Caverna S (difficolta 1, diamanti richiesti 14, tempo 20)
        """
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        W       X          Ww w w w w w w w w w 
        W                  Ww w w w w w w w w w 
        W                  Ww w w w w w w w w w 
        W                  Ww w w w w w w w w w 
        W                 PWw w w w w w w w w w 
        W                  Ww w w w w w w w w w 
        W              qqqqWw w w w w w w w w w 
        W              qqqqWw w w w w w w w w w 
        W              qqqqWw w w w w w w w w w 
        WddddddddddddddqqqqWw w w w w w w w w w 
        WWWWWWWWWWWWWWWWWWWWw w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        """,
        // Caverna T (difficolta 1, diamanti richiesti 6, tempo 20)
        """
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        W..X.......rrr.....Ww w w w w w w w w w 
        W..........rrr.....Ww w w w w w w w w w 
        W..................Ww w w w w w w w w w 
        W..........MMM.....Ww w w w w w w w w w 
        W.......r..   .....Ww w w w w w w w w w 
        W........r.   .....Ww w w w w w w w w w 
        W.........r   .....Ww w w w w w w w w w 
        W........P.MMM.....Ww w w w w w w w w w 
        W..........   .....Ww w w w w w w w w w 
        W..........   .....Ww w w w w w w w w w 
        WWWWWWWWWWWWWWWWWWWWw w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        w w w w w w w w w w w w w w w w w w w w 
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        """
    ];

    private static string testMap = """
        WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW
        WX......r..................d..........PW
        W......................................W
        W......................................W
        W..............     ...................W
        W..............     ...................W
        W..............     ...................W
        W..............B    ...................W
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
        """;

    private static LevelSettings testLevelSettings = new() { amoebaGrowTime = 10, caveTime = 10, diamondExtraPoints = 15, diamondPoints = 10, diamondsNeeded = 12 };

    private static LevelSettings[] settings = [
        new () {amoebaGrowTime = 10, caveTime = 150, diamondExtraPoints = 15, diamondPoints = 10, diamondsNeeded = 12},
        new () {amoebaGrowTime = 10, caveTime = 150, diamondExtraPoints = 15, diamondPoints = 10, diamondsNeeded = 10},
        new () {amoebaGrowTime = 10, caveTime = 150, diamondExtraPoints = 15, diamondPoints = 10, diamondsNeeded = 24},
        new () {amoebaGrowTime = 10, caveTime = 120, diamondExtraPoints = 15, diamondPoints = 10, diamondsNeeded = 36},
        new () {amoebaGrowTime = 10, caveTime = 150, diamondExtraPoints = 15, diamondPoints = 10, diamondsNeeded = 4},
        new () {amoebaGrowTime = 10, caveTime = 150, diamondExtraPoints = 15, diamondPoints = 10, diamondsNeeded = 4},
        new () {amoebaGrowTime = 10, caveTime = 120, diamondExtraPoints = 15, diamondPoints = 10, diamondsNeeded = 15},
        new () {amoebaGrowTime = 10, caveTime = 120, diamondExtraPoints = 15, diamondPoints = 10, diamondsNeeded = 10},
        new () {amoebaGrowTime = 10, caveTime = 150, diamondExtraPoints = 15, diamondPoints = 10, diamondsNeeded = 75},
        new () {amoebaGrowTime = 10, caveTime = 150, diamondExtraPoints = 15, diamondPoints = 10, diamondsNeeded = 12},
        new () {amoebaGrowTime = 10, caveTime = 120, diamondExtraPoints = 15, diamondPoints = 10, diamondsNeeded = 6},
        new () {amoebaGrowTime = 10, caveTime = 180, diamondExtraPoints = 15, diamondPoints = 10, diamondsNeeded = 19},
        new () {amoebaGrowTime = 10, caveTime = 160, diamondExtraPoints = 15, diamondPoints = 10, diamondsNeeded = 50},
        new () {amoebaGrowTime = 10, caveTime = 150, diamondExtraPoints = 15, diamondPoints = 10, diamondsNeeded = 30},
        new () {amoebaGrowTime = 10, caveTime = 120, diamondExtraPoints = 15, diamondPoints = 10, diamondsNeeded = 15},
        new () {amoebaGrowTime = 10, caveTime = 150, diamondExtraPoints = 15, diamondPoints = 10, diamondsNeeded = 12},
        new () {amoebaGrowTime = 10, caveTime = 10, diamondExtraPoints = 15, diamondPoints = 10, diamondsNeeded = 6},
        new () {amoebaGrowTime = 10, caveTime = 15, diamondExtraPoints = 15, diamondPoints = 10, diamondsNeeded = 16},
        new () {amoebaGrowTime = 10, caveTime = 20, diamondExtraPoints = 15, diamondPoints = 10, diamondsNeeded = 14},
        new () {amoebaGrowTime = 10, caveTime = 20, diamondExtraPoints = 15, diamondPoints = 10, diamondsNeeded = 6}
    ];

    public static string GetLevelMap(int level)
    {
        return maps[level].Replace("\r", "").Replace("\n", "");
    }

    public static string GetTestLevelMap()
    {
        return testMap.Replace("\r", "").Replace("\n", "");
    }

    public static LevelSettings GetLevelSettings(int level)
    {
        return settings[level];
    }

    public static LevelSettings GetTestLevelSettings()
    {
        return testLevelSettings;
    }

    public static LevelSettings GenerateSettings(Random rnd)
    {
        return null;
    }
}