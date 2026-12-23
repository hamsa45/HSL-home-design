// web page: draw with fewer pixels when the phone is slow (1 = the sharpness chosen by the page)
mergeInto(LibraryManager.library, {
  // is the mouse held by the page? (a browser may refuse, and Esc frees it)
  HouseMouse: function () { return document.pointerLockElement ? 1 : 0; },
  // the language was changed inside the house: the page keeps it for the next visit
  HouseLanguage: function (english) { if (window.houseLanguage) window.houseLanguage(english ? "en" : "te", true); },
  // back to all houses: the page shows its home screen again
  HouseHomePage: function () { if (window.houseHome) window.houseHome(); },
  HousePixels: function (part) {
    if (!Module.houseFull) Module.houseFull = Module.devicePixelRatio || window.devicePixelRatio || 1;
    Module.devicePixelRatio = Module.houseFull * part;
  }
});
