# -*- coding: utf-8 -*-
import ctypes
import datetime
import pathlib

from PIL import ImageGrab


def pictures_dir():
    class GUID(ctypes.Structure):
        _fields_ = [('Data1', ctypes.c_ulong), ('Data2', ctypes.c_ushort),
                    ('Data3', ctypes.c_ushort), ('Data4', ctypes.c_ubyte * 8)]

    # FOLDERID_Pictures
    folder_id = GUID(0x33E28130, 0x4E1E, 0x4676,
                     (ctypes.c_ubyte * 8)(0x83, 0x5A, 0x98, 0x39,
                                          0x5C, 0x3B, 0xC3, 0xBB))
    path = ctypes.c_wchar_p()
    shell32 = ctypes.windll.shell32
    if shell32.SHGetKnownFolderPath(ctypes.byref(folder_id), 0, None,
                                    ctypes.byref(path)) == 0:
        result = pathlib.Path(path.value)
        ctypes.windll.ole32.CoTaskMemFree(path)
        return result
    return pathlib.Path.home() / 'Pictures'


def main():
    user32 = ctypes.windll.user32
    hwnd = user32.FindWindowW('Shell_TrayWnd', None)
    if not hwnd:
        raise SystemExit('Shell_TrayWnd not found')
    rect = (ctypes.c_long * 4)()
    user32.GetWindowRect(hwnd, rect)
    bbox = tuple(rect)
    img = ImageGrab.grab(bbox=bbox, all_screens=True)
    stamp = datetime.datetime.now().strftime('%Y%m%d_%H%M%S')
    out = pictures_dir() / f'taskbar_{stamp}.png'
    out.parent.mkdir(parents=True, exist_ok=True)
    img.save(out)
    print(out)


if __name__ == '__main__':
    main()
