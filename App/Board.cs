using System;
using GHIElectronics.Endpoint.Pins;
using GHIElectronics.Endpoint.Core;
using HomeLabsOne.Unified.Drivers.Motion;

namespace HomeLabsOne.Endpoint.Drivers.Motion
{
	public class Board
	{
		private readonly Tmc5160 stepperController = new();

		public Board()
		{
			stepperController.OpenSpi( EPDomino24.Spi.Spi1, EPDomino24.Gpio.Pin.PA0 );

			var configuration = Tmc5160.Configuration.Create()
				.WithMotor( motor => motor
					.RunCurrentScale( 24 )
					.HoldCurrentScale( 12 )
					.HoldDelay( 6 )
					.GlobalScaler( 128 ) )
				.WithDriver( driver => driver.UseStealthChop() )
				.WithMotion( motion => motion
					.MaximumVelocity( 100000 )
					.MaximumAcceleration( 1000 )
					.MaximumDeceleration( 1000 )
					.FirstDeceleration( 1000 ) )
				.Build();
		}
	}
}
