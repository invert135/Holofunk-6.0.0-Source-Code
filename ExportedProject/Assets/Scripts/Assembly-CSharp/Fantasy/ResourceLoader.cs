using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace Fantasy
{
	public static class ResourceLoader
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CLoadStreamingAudio_003Ed__1 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<AudioClip> _003C_003Et__builder;

			public string path;

			private AudioClip _003Cclip_003E5__2;

			private UnityWebRequest _003Cuwr_003E5__3;

			private TaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public static T Load<T>(string path) where T : Object
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CLoadStreamingAudio_003Ed__1))]
		public static Task<AudioClip> LoadStreamingAudio(string path)
		{
			return null;
		}
	}
}
