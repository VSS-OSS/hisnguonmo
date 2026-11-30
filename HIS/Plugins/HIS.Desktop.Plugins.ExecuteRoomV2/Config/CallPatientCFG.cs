/* IVT
 * @Project : hisnguonmo
 * Copyright (C) 2017 INVENTEC
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with this program. If not, see <http://www.gnu.org/licenses/>.
 */
using HIS.Desktop.LocalStorage.ConfigApplication;
using HIS.Desktop.LocalStorage.HisConfig;
using System;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.Config
{
    /// <summary>
    /// Config keys and protocol constants of the call-patient function.
    /// Keys copied from HIS.Desktop.Plugins.ExecuteRoom (AppConfigKey.cs, SdaConfigKeys.cs).
    /// </summary>
    internal class CallPatientCFG
    {
        /// <summary>Application config: "1" = call patients through the CPA queue software.</summary>
        internal const string CONFIG_KEY__DANG_KY_TIEP_DON__GOI_BENH_NHAN_BANG_PHAN_MEM_CPA = "CONFIG_KEY__DANG_KY_TIEP_DON__GOI_BENH_NHAN_BANG_CPA";
        /// <summary>System config: template of the sentence spoken by the loudspeaker.</summary>
        internal const string CALL_PATIENT_FORMAT = "HIS.EXECUTE_ROOM.CALL_PATIENT_FORMAT";
        /// <summary>System config: speech engine used by Inventec.Speech.</summary>
        internal const string SPEECH__TYPE_SPEECH_CFG = "Inventec.Speech.TypeSpeechCFG";

        internal const string VALUE__TRUE = "1";
        /// <summary>Value "yes" of the flag columns (HAS_CHILD, IS_WAIT_CHILD).</summary>
        internal const short FLAG__TRUE = 1;

        #region Keys of the spoken template (HIS.EXECUTE_ROOM.CALL_PATIENT_FORMAT)
        internal const string FORMAT_KEY__ROOM_NAME = "ROOM_NAME";
        internal const string FORMAT_KEY__ROOM_ADDRESS = "ROOM_ADDRESS";
        internal const string FORMAT_KEY__PATIENT_NAME = "PATIENT_NAME";
        internal const string FORMAT_KEY__YOB = "YOB";
        internal const string FORMAT_KEY__NUM_ORDER = "NUM_ORDER";
        internal const string FORMAT_KEY__YOB_STR = "YOB_STR";
        internal const string FORMAT_KEY__NUM_ORDER_STR = "NUM_ORDER_STR";
        internal const string FORMAT_KEY__ROOM_ADDRESS_SPLIT = "ROOM_ADDRESS_SPLIT";
        #endregion

        #region CPA protocol
        /// <summary>Patient is neither waiting nor missed.</summary>
        internal const int CPA_PATIENT_TYPE__OTHER = 0;
        /// <summary>Patient is waiting and has not been called.</summary>
        internal const int CPA_PATIENT_TYPE__WAITING = 1;
        /// <summary>Patient was called at least once and is still waiting (missed).</summary>
        internal const int CPA_PATIENT_TYPE__MISSED = 2;
        /// <summary>Note sent to the CPA software for a request whose child requests have results. Protocol value, kept as in ExecuteRoom.</summary>
        internal const string CPA_NOTE__HAS_RESULT = "C\u00f3 KQ";
        /// <summary>name/year of birth/order number/request id/note/time/priority.</summary>
        internal const string CPA_PATIENT_TEXT_FORMAT = "{0}/{1}/{2}/{3}/{4}/{5}/{6}";
        #endregion

        /// <summary>Pause before each patient when a group is called by the loudspeaker (milliseconds).</summary>
        internal const int SPEECH_GROUP_DELAY = 2000;

        /// <summary>True when the room calls patients through the CPA queue software.</summary>
        internal static bool IsCallByCpa
        {
            get
            {
                try
                {
                    return ConfigApplicationWorker.Get<string>(CONFIG_KEY__DANG_KY_TIEP_DON__GOI_BENH_NHAN_BANG_PHAN_MEM_CPA) == VALUE__TRUE;
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Warn(ex);
                }
                return false;
            }
        }

        internal static string CallPatientFormat
        {
            get
            {
                try
                {
                    return HisConfigs.Get<string>(CALL_PATIENT_FORMAT);
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Warn(ex);
                }
                return null;
            }
        }

        internal static string TypeSpeech
        {
            get
            {
                try
                {
                    return HisConfigs.Get<string>(SPEECH__TYPE_SPEECH_CFG);
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Warn(ex);
                }
                return null;
            }
        }
    }
}
