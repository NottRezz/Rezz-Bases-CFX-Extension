using CitizenFX.Core;
using CitizenFX.Core.Native;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rezz_Bases_Client
{
    internal class Utility
    {
        internal class RaycastResult
        {
            public bool Hit { get; set; }
            public Vector3 HitCoords { get; set; }
            public int EntityHit { get; set; }
        }

        internal static class RaycastUtility
        {
            public static RaycastResult DoRaycast(float maxDistance, bool debug = false)
            {
                int ped = API.PlayerPedId();
                Vector3 coords = API.GetEntityCoords(ped, true,true);
                Vector3 camRot = API.GetGameplayCamRot(2);

                Vector3 forward = new Vector3(
                    (float)(-Math.Sin(camRot.Z * Math.PI / 180.0) * Math.Abs(Math.Cos(camRot.X * Math.PI / 180.0))),
                    (float)(Math.Cos(camRot.Z * Math.PI / 180.0) * Math.Abs(Math.Cos(camRot.X * Math.PI / 180.0))),
                    (float)(Math.Sin(camRot.X * Math.PI / 180.0))
                );

                Vector3 endCoords = coords + forward * maxDistance;

                int rayHandle = API.StartShapeTestRay(
                    coords.X, coords.Y, coords.Z,
                    endCoords.X, endCoords.Y, endCoords.Z,
                    -1, ped, 0
                );

                bool hit = false;
                Vector3 hitCoords = Vector3.Zero;
                Vector3 surfaceNormal = Vector3.Zero;
                int entityHit = 0;

                API.GetShapeTestResult(rayHandle, ref hit, ref hitCoords, ref surfaceNormal, ref entityHit);

                if (debug)
                {
                    API.DrawLine(
                        coords.X, coords.Y, coords.Z,
                        endCoords.X, endCoords.Y, endCoords.Z,
                        255, 0, 0, 200
                    );
                }

                return new RaycastResult
                {
                    Hit = hit,
                    HitCoords = hitCoords,
                    EntityHit = entityHit
                };
            }
        }
    }
}
