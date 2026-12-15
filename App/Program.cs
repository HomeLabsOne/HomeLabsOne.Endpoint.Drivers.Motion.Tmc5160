using System;
using System.Diagnostics;
using GHIElectronics.Endpoint.Core;
using GHIElectronics.Endpoint.Pins;
using HomeLabsOne.Unified.Drivers.Motion;

namespace HomeLabsOne.Endpoint.Drivers.Motion.Tmc5160.App
{
	internal class Program
	{
		static void Main()
		{
			var configuration = Tmc5160Configuration.Create()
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
