mergeInto(LibraryManager.library, {
  NightButtons: function () {
    if (!navigator.getGamepads) return -1;
    var devices;
    try { devices = navigator.getGamepads(); } catch (ex) { return -1; }
    var bits = -1;
    for (var i=0; i<devices.length; ++i) {
      var pad=devices[i];
      if (!pad || !pad.connected || pad.mapping!=='standard') continue;
      if (bits<0) bits=0;
      for (var j=0; j<pad.buttons.length && j<20; ++j)
        if (pad.buttons[j].pressed) bits|=(1<<j);
    }
    return bits;
  },
  NightPage: function (name) {
    window.dispatchEvent(new CustomEvent('nightshift-page', {detail:UTF8ToString(name)}));
  }
});
