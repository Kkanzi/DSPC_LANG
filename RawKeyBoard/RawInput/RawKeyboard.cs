using System;
using System.Diagnostics;
using System.Globalization;
using System.ComponentModel;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Data;

namespace RawInput_dll
{
	public sealed class RawKeyboard
	{
		private readonly Dictionary<IntPtr,KeyPressEvent> _deviceList = new Dictionary<IntPtr,KeyPressEvent>();
		public delegate void DeviceEventHandler(object sender, RawInputEventArg e);
		public event DeviceEventHandler KeyPressed;
		readonly object _padLock = new object();
		public int NumberOfKeyboards { get; private set; }
		static InputData _rawBuffer;

        public DataTable dtDevice = new DataTable();

        bool IsGetAllDevice = false;


        public RawKeyboard(IntPtr hwnd, bool captureOnlyInForeground, DataTable _dtDevice, bool _IsGetAllDevice)
		{
            IsGetAllDevice = _IsGetAllDevice;

            var rid = new RawInputDevice[1];

            rid[0].UsagePage = HidUsagePage.GENERIC;
            rid[0].Usage = HidUsage.Keyboard;
            rid[0].Flags = (captureOnlyInForeground ? RawInputDeviceFlags.NONE : RawInputDeviceFlags.INPUTSINK) | RawInputDeviceFlags.DEVNOTIFY;
            rid[0].Target = hwnd;

            if (!myWin32.RegisterRawInputDevices(rid, (uint)rid.Length, (uint)Marshal.SizeOf(rid[0])))
            {
                throw new ApplicationException("Failed to register raw input device(s).");
            }

            dtDevice = _dtDevice;
		}

		public void EnumerateDevices()
		{
			lock (_padLock)
			{
				_deviceList.Clear();

				var keyboardNumber = 0;

                var globalDevice = new KeyPressEvent
                {
                    DeviceName = "Global Keyboard",
                    DeviceHandle = IntPtr.Zero,
                    DeviceType = myWin32.GetDeviceType(DeviceType.RimTypekeyboard),
                    Name = "Fake Keyboard. Some keys (ZOOM, MUTE, VOLUMEUP, VOLUMEDOWN) are sent to rawinput with a handle of zero.",
                    Source = keyboardNumber++.ToString(CultureInfo.InvariantCulture)
                };

                _deviceList.Add(globalDevice.DeviceHandle, globalDevice);

                var numberOfDevices = 0;
				uint deviceCount = 0;
				var dwSize = (Marshal.SizeOf(typeof(Rawinputdevicelist)));

				if (myWin32.GetRawInputDeviceList(IntPtr.Zero, ref deviceCount, (uint)dwSize) == 0)
				{
					var pRawInputDeviceList = Marshal.AllocHGlobal((int)(dwSize * deviceCount));
					myWin32.GetRawInputDeviceList(pRawInputDeviceList, ref deviceCount, (uint)dwSize);

					for (var i = 0; i < deviceCount; i++)
					{
						uint pcbSize = 0;

						// On Window 8 64bit when compiling against .Net > 3.5 using .ToInt32 you will generate an arithmetic overflow. Leave as it is for 32bit/64bit applications
						var rid = (Rawinputdevicelist)Marshal.PtrToStructure(new IntPtr((pRawInputDeviceList.ToInt64() + (dwSize * i))), typeof(Rawinputdevicelist));

						myWin32.GetRawInputDeviceInfo(rid.hDevice, RawInputDeviceInfo.RIDI_DEVICENAME, IntPtr.Zero, ref pcbSize);

						if (pcbSize <= 0) continue;

						var pData = Marshal.AllocHGlobal((int)pcbSize);
						myWin32.GetRawInputDeviceInfo(rid.hDevice, RawInputDeviceInfo.RIDI_DEVICENAME, pData, ref pcbSize);
						var deviceName = Marshal.PtrToStringAnsi(pData);

                        if (rid.dwType == DeviceType.RimTypekeyboard || rid.dwType == DeviceType.RimTypeHid)
						{
                            if(IsGetAllDevice)
                            {
                                var deviceDesc = myWin32.GetDeviceDescription(deviceName);

                                var dInfo = new KeyPressEvent
                                {
                                    DeviceName = Marshal.PtrToStringAnsi(pData),
                                    DeviceHandle = rid.hDevice,
                                    DeviceType = myWin32.GetDeviceType(rid.dwType),
                                    Name = deviceDesc,
                                    Source = keyboardNumber++.ToString(CultureInfo.InvariantCulture)
                                };

                                if (!_deviceList.ContainsKey(rid.hDevice))
                                {
                                    numberOfDevices++;
                                    _deviceList.Add(rid.hDevice, dInfo);
                                }
                            }
                            else
                            {
                                if (dtDevice != null && dtDevice.Rows.Count > 0)
                                {
                                    DataRow[] drs = dtDevice.Select($@"DeviceName = '{deviceName}'");
                                    if (drs != null && drs.Length > 0)
                                    {
                                        var deviceDesc = myWin32.GetDeviceDescription(deviceName);

                                        var dInfo = new KeyPressEvent
                                        {
                                            DeviceName = Marshal.PtrToStringAnsi(pData),
                                            DeviceHandle = rid.hDevice,
                                            DeviceType = myWin32.GetDeviceType(rid.dwType),
                                            Name = deviceDesc,
                                            Source = keyboardNumber++.ToString(CultureInfo.InvariantCulture)
                                        };

                                        if (!_deviceList.ContainsKey(rid.hDevice))
                                        {
                                            numberOfDevices++;
                                            _deviceList.Add(rid.hDevice, dInfo);
                                        }
                                    }
                                }
                            }
						}

						Marshal.FreeHGlobal(pData);
					}

					Marshal.FreeHGlobal(pRawInputDeviceList);

					NumberOfKeyboards = numberOfDevices;
					Debug.WriteLine("EnumerateDevices() found {0} Keyboard(s)", NumberOfKeyboards);
					return;
				}
			}
			
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
	   
		public void ProcessRawInput(IntPtr hdevice)
		{
			//Debug.WriteLine(_rawBuffer.data.keyboard.ToString());
			//Debug.WriteLine(_rawBuffer.data.hid.ToString());
			//Debug.WriteLine(_rawBuffer.header.ToString());

			if (_deviceList.Count == 0) return;

			var dwSize = 0;
			myWin32.GetRawInputData(hdevice, DataCommand.RID_INPUT, IntPtr.Zero, ref dwSize, Marshal.SizeOf(typeof(Rawinputheader)));

            if (dwSize != myWin32.GetRawInputData(hdevice, DataCommand.RID_INPUT, out _rawBuffer, ref dwSize, Marshal.SizeOf(typeof (Rawinputheader))))
			{
				Debug.WriteLine("Error getting the rawinput buffer");
				return;
			}

			int virtualKey = _rawBuffer.data.keyboard.VKey;
			int makeCode = _rawBuffer.data.keyboard.Makecode;
			int flags = _rawBuffer.data.keyboard.Flags;

            if (virtualKey == myWin32.KEYBOARD_OVERRUN_MAKE_CODE) return;

            var isE0BitSet = ((flags & myWin32.RI_KEY_E0) != 0);

			KeyPressEvent keyPressEvent;

			if (_deviceList.ContainsKey(_rawBuffer.header.hDevice))
			{
				lock (_padLock)
				{
					keyPressEvent = _deviceList[_rawBuffer.header.hDevice];
				}
			}
			else
			{
				Debug.WriteLine("Handle: {0} was not in the device list.", _rawBuffer.header.hDevice);
				return;
			}

			var isBreakBitSet = ((flags & myWin32.RI_KEY_BREAK) != 0);
			
			keyPressEvent.KeyPressState = isBreakBitSet ? "BREAK" : "MAKE"; 
			keyPressEvent.Message = _rawBuffer.data.keyboard.Message;
			keyPressEvent.VKeyName = KeyMapper.GetKeyName(VirtualKeyCorrection(virtualKey, isE0BitSet, makeCode)).ToUpper();
			keyPressEvent.VKey = virtualKey;
		   
			if (KeyPressed != null)
			{
				KeyPressed(this, new RawInputEventArg(keyPressEvent));
			}
		}

		private static int VirtualKeyCorrection(int virtualKey, bool isE0BitSet, int makeCode)
		{
			var correctedVKey = virtualKey;

			if (_rawBuffer.header.hDevice == IntPtr.Zero)
			{
				// When hDevice is 0 and the vkey is VK_CONTROL indicates the ZOOM key
				if (_rawBuffer.data.keyboard.VKey == myWin32.VK_CONTROL)
				{
					correctedVKey = myWin32.VK_ZOOM;
				}
			}
			else
			{
				switch (virtualKey)
				{
					// Right-hand CTRL and ALT have their e0 bit set 
					case myWin32.VK_CONTROL:
						correctedVKey = isE0BitSet ? myWin32.VK_RCONTROL : myWin32.VK_LCONTROL;
						break;
					case myWin32.VK_MENU:
						correctedVKey = isE0BitSet ? myWin32.VK_RMENU : myWin32.VK_LMENU;
						break;
					case myWin32.VK_SHIFT:
						correctedVKey = makeCode == myWin32.SC_SHIFT_R ? myWin32.VK_RSHIFT : myWin32.VK_LSHIFT;
						break;
					default:
						correctedVKey = virtualKey;
						break;
				}
			}

			return correctedVKey;
		}
	}
}
