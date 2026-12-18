using System.Media;
using System.Windows;
using PoGame.Core.Models;

namespace PoGame.App.Audio;

/// <summary>
/// 駒を裏返したときに、表示される側の動物（犬またはネズミ）の鳴き声を再生するクラスです。
/// アプリ内に同梱された WAV リソースのみを使用するため、オフライン環境でも確実に動作します。
/// </summary>
public sealed class AnimalSoundPlayer
{
    private static readonly Uri DogSoundUri = new("pack://application:,,,/Assets/dog.wav", UriKind.Absolute);
    private static readonly Uri MouseSoundUri = new("pack://application:,,,/Assets/mouse.wav", UriKind.Absolute);

    /// <summary>
    /// 音声がミュート（消音）されているかどうかを取得・設定します。
    /// </summary>
    public bool IsMuted { get; set; }

    /// <summary>
    /// 指定された駒（裏返って新しく表示された面）の動物の鳴き声を再生します。
    /// 音声出力デバイスがない環境や再生エラー時でも、ゲームが止まらないよう安全に無視します。
    /// </summary>
    /// <param name="shownAnimal">新しく表になった動物の駒</param>
    public void PlayAnimalVoice(CellState shownAnimal)
    {
        if (IsMuted || shownAnimal == CellState.Empty)
        {
            return;
        }

        Uri targetUri = shownAnimal == CellState.Dog ? DogSoundUri : MouseSoundUri;

        try
        {
            var resourceInfo = Application.GetResourceStream(targetUri);
            if (resourceInfo?.Stream is null)
            {
                return;
            }

            // Stream は非同期再生中に閉じられないよう、MemoryStream にコピーして再生するか同期／安全な寿命で扱います
            using var stream = resourceInfo.Stream;
            using var player = new SoundPlayer(stream);
            player.Load();
            player.Play();
        }
        catch
        {
            // 音声デバイスが接続されていない PC 等でも、対局進行に影響を与えないため例外は握りつぶします
        }
    }
}
