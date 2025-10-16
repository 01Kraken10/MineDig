mergeInto(LibraryManager.library, {

  GetLanguage: function() {
    var lang = ysdk.environment.i18n.lang;
    var BufferSize = lengthBytesUTF8(lang) + 1;
    var buffer = _malloc(BufferSize);
    stringToUTF8(lang, buffer, BufferSize);
    return buffer;
  }

});