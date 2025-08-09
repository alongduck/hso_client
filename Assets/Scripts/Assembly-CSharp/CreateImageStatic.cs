public class CreateImageStatic
{
    public static void LoadImage()
    {
        PaintInfoGameScreen.loadPaintInfo();
        AvMain.imgLock = mImage.createImage("/interface/lock.png");
        AvMain.imgGlass = mImage.createImage("/interface/glass.png");
        AvMain.imghpmp = mImage.createImage("/interface/hp_mp.png");
        AvMain.imgInfo = mImage.createImage("/interface/infochar.png");
        AvMain.imgBackInfo = mImage.createImage("/interface/backinfo.png");
        AvMain.fraQuest = new FrameImage(mImage.createImage("/interface/quest.png"), 12, 19);
        AvMain.imgFocusMap = mImage.createImage("/interface/focusmap.png");
        AvMain.imgcolorhpmp = mImage.createImage("/interface/color_hp_mp.png");
        AvMain.imgcolorhpmp_back = mImage.createImage("/interface/color_hp_mpback.png");
        AvMain.imgDelaySkill = mImage.createImage("/interface/delayskill.png");
        AvMain.imgLoadImg = mImage.createImage("/interface/loadimg.png");
        AvMain.imgEyeDie = mImage.createImage("/interface/eyedie.png");
        AvMain.imgHotKey = mImage.createImage("/interface/hotkey.png");
        AvMain.imgHotKey2 = mImage.createImage("/interface/hotkey2.png");
        AvMain.imgMess = mImage.createImage("/interface/mess.png");
        AvMain.imgicongt = mImage.createImage("/interface/gt.png");
        AvMain.imgColorItem = mImage.createImage("/interface/coloritem.png");
        if (mGraphics.zoomLevel < 3)
        {
            AvMain.fraPk = new FrameImage(mImage.createImage("/interface/iconpk.png"), 12, 12);
        }
        else
        {
            AvMain.fraPkArr = new FrameImage[33];
            for (int i = 0; i < AvMain.fraPkArr.Length; i++)
            {
                AvMain.fraPkArr[i] = new FrameImage(mImage.createImage("/interface/images/" + (i + 1) + ".png"), 12, 12);
            }
        }
        AvMain.fraStar = new FrameImage(mImage.createImage("/interface/ar.png"), 15, 15);
        AvMain.fraObjMiniMap = new FrameImage(mImage.createImage("/interface/objminimap.png"), 7, 7);
        AvMain.fraDiamond = new FrameImage(mImage.createImage("/interface/screentab4.png"), 14, 14);
        AvMain.fraPlayerDie = new FrameImage(mImage.createImage("/interface/die_char.png"), 28, 42);
        for (int j = 0; j < AvMain.tab.Length; j++)
        {
            AvMain.tab[j] = mImage.createImage("/interface/tab" + j + ".png");
        }
        if (AvMain.tab[0] != null && AvMain.tab[0].image != null)
            AvMain.wimg = mImage.getImageWidth(AvMain.tab[0].image);
        AvMain.imgtextfield = mImage.createImage("/interface/textf.png");
        MainObject.focus = mImage.createImage("/interface/focus.png");
        MainObject.newfocus = mImage.createImage("/interface/newfocus.png");
        MainObject.shadow = mImage.createImage("/shadow.png");
        MainObject.shadow1 = mImage.createImage("/shadow1.png");
        MainObject.water = mImage.createImage("/water.png");
        BackGround.LoadBackGround();
        AvMain.imgSelect = mImage.createImage("/interface/selected_hand.png");
        MsgDialog.fraWaiting = new FrameImage(mImage.createImage("/interface/waiting.png"), 18, 18);
        if (mSystem.isIP_TrucTiep)
        {
            LoginScreen.logo = mImage.createImage("/interface/logoip.png");
        }
        else
        {
            LoginScreen.logo = mImage.createImage("/interface/logo.png");
        }
        for (int k = 0; k < MainTabNew.imgTab.Length; k++)
        {
            MainTabNew.imgTab[k] = mImage.createImage("/interface/screentab" + k + ".png");
        }
        AvMain.imgPopup = mImage.createImage("/interface/popup.png");
        for (int l = 0; l < PopupChat.mPopup.Length; l++)
        {
            PopupChat.mPopup[l] = mImage.createImage("/interface/chatpopup" + l + ".png");
        }
        PaintInfoGameScreen.imgInfoFocus = mImage.createImage("/interface/infofocus.png");
        PaintInfoGameScreen.imgauto = mImage.createImage("/interface/iconauto.png");
        PaintInfoGameScreen.imgxp = mImage.createImage("/interface/iconxp.png");
        PaintInfoGameScreen.fraStatusArea = new FrameImage(mImage.createImage("/interface/statusarea.png"), 11, 11);
        PaintInfoGameScreen.fralevelup = new FrameImage(mImage.createImage("/interface/levelup.png"), 11, 11);
        if (AvMain.imgFocusMap != null)
            WorldMapScreen.fraMyPos = new FrameImage(AvMain.imgFocusMap, 10, 10);
        PaintInfoGameScreen.fraFocusIngame = new FrameImage(mImage.createImage("/interface/focusingame.png"), 32, 11);
        PaintInfoGameScreen.fraEvent = new FrameImage(mImage.createImage("/interface/event.png"), 22, 22);
        Item.fraeffitemdrop = new FrameImage(mImage.createImage("/interface/effitemdrop.png"), 15, 15);
        AvMain.fraMonSample = new FrameImage(mImage.createImage("/interface/monsample.png"), 36, 36);
        Point.FraEffInMap = new FrameImage[1];
        Point.FraEffInMap[0] = new FrameImage(mImage.createImage("/interface/eff_inmap0.png"), 16, 16);
        MainTabNew.img_skIcn = mImage.createImage("/interface/sk_icn.png");
        MainTabNew.img_pkIcn = mImage.createImage("/interface/pk_icn.png");
        MainTabNew.img_arenaIcn = mImage.createImage("/interface/arena_icn.png");
        PaintInfoGameScreen.imgArenaIcon = new FrameImage(mImage.createImage("/interface/iconarena.png"), 18, 18);
        if (!mSystem.isj2me)
        {
            for (int m = 0; m < AvMain.imghitScr.Length; m++)
            {
                AvMain.imghitScr[m] = mImage.createImage("/interface/hitscr" + m + ".png");
            }
            for (int n = 0; n < PaintInfoGameScreen.imgHitWidth.Length; n++)
            {
                if (AvMain.imghitScr[n] != null && AvMain.imghitScr[n].image != null)
                {
                    PaintInfoGameScreen.imgHitWidth[n] = mImage.getImageWidth(AvMain.imghitScr[n].image);
                    PaintInfoGameScreen.imgHitHeight[n] = mImage.getImageHeight(AvMain.imghitScr[n].image);
                }
            }
        }
        AvMain.imgRect = mImage.createImage("/interface/rect.png");
        ItemMap.img_HouseArena_Die = new FrameImage[4];
        int[] array = new int[4] { 72, 112, 94, 105 };
        int[] array2 = new int[4] { 74, 57, 54, 63 };
        for (int num = 0; num < 4; num++)
        {
            ItemMap.img_HouseArena_Die[num] = new FrameImage(mImage.createImage("/bg/nhabe" + (num + 1) + ".png"), array[num], array2[num]);
        }
        AvMain.imgStun = new FrameImage(143);
        AvMain.imgSleep = new FrameImage(142);
        AvMain.fraPlayerNo = new FrameImage(139);
        AvMain.imgSelect_1 = mImage.createImage("/interface/imgselect_1.png");
        AvMain.fraFogetPass = new FrameImage(mImage.createImage("/point/fgpass.png"), 14, 14);
        AvMain.imgcolorhpSmall_back = mImage.createImage("/interface/imghpsmall_back.png");
        AvMain.imgcolorhpSmall = mImage.createImage("/interface/imghpsmall.png");
        if (AvMain.imgcolorhpmp_back != null && AvMain.imgcolorhpmp_back.image != null)
        {
            PaintInfoGameScreen.WBlackclolor = mImage.getImageWidth(AvMain.imgcolorhpmp_back.image);
        }
        if (AvMain.imgcolorhpmp != null && AvMain.imgcolorhpmp.image != null)
        {
            PaintInfoGameScreen.WRedclor = mImage.getImageWidth(AvMain.imgcolorhpmp.image);
        }
        MainObject.weaponEff_Gem = new FrameImage[2];
        MainObject.weaponEff_Gem[0] = new FrameImage(150);
        MainObject.weaponEff_Gem[1] = new FrameImage(151);
        AvMain.img18Plus = mImage.createImage("/interface/18.png");
    }
}
