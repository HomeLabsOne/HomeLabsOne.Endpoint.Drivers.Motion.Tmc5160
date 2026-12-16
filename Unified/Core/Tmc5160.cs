using System;
using System.Device.Spi;
using GHIElectronics.Endpoint.Core;

namespace HomeLabsOne.Unified.Drivers.Motion
{
	/// <summary>
	/// Provides register access to a TMC5160 device and supports resource cleanup.
	/// </summary>
	public sealed partial class Tmc5160 : ITransport, IDisposable
	{
		private bool disposed;
		private SpiDevice tmc5160Device = null!;

		public Tmc5160()
		{
		}

		/// <summary>
		/// Opens an SPI connection.
		/// </summary>
		/// <param name="spiControllerId">The identifier of the SPI controller.</param>
		/// <param name="chipSelectPinId">The identifier of the chip-select pin.</param>
		public void OpenSpi( int spiControllerId, int chipSelectPinId )
		{
			SpiController.Initialize( spiControllerId );

			var settings = new SpiConnectionSettings( spiControllerId )
			{
				ClockFrequency = 1_000_000,
				Mode = SpiMode.Mode0,
				ChipSelectLine = chipSelectPinId,
			};

			tmc5160Device = SpiDevice.Create( settings );
		}

		public uint ReadRegister( byte address )
		{
			return 0;
		}

		public void WriteRegister( byte address, uint value )
		{
		}

		/// <summary>
		/// Releases the resources used by the device.
		/// </summary>
		/// <remarks>Subsequent calls have no effect.</remarks>
		public void Dispose()
		{
			if( this.disposed )
			{
				return;
			}

			this.disposed = true;
		}
	}
}
