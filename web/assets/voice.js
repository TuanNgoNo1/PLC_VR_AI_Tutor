export const MAX_SECONDS = 30;
const outputRate = 16000;

export function encodeWav(samples, inputRate) {
  const stride = inputRate / outputRate;
  const count = Math.min(outputRate * MAX_SECONDS, Math.floor(samples.length / stride));
  if (!count) throw new Error("Chưa có âm thanh. Hãy thu lại.");
  const data = new DataView(new ArrayBuffer(44 + count * 2));
  const write = (at, text) => Array.from(text).forEach((character, i) => data.setUint8(at + i, character.charCodeAt(0)));
  write(0, "RIFF");
  data.setUint32(4, 36 + count * 2, true);
  write(8, "WAVEfmt ");
  data.setUint32(16, 16, true);
  data.setUint16(20, 1, true);
  data.setUint16(22, 1, true);
  data.setUint32(24, outputRate, true);
  data.setUint32(28, outputRate * 2, true);
  data.setUint16(32, 2, true);
  data.setUint16(34, 16, true);
  write(36, "data");
  data.setUint32(40, count * 2, true);
  for (let i = 0; i < count; i++) {
    const from = Math.floor(i * stride);
    const to = Math.max(from + 1, Math.floor((i + 1) * stride));
    let total = 0;
    for (let j = from; j < to; j++) total += samples[j];
    const sample = Math.max(-1, Math.min(1, total / (to - from)));
    data.setInt16(44 + 2 * i, sample < 0 ? sample * 32768 : sample * 32767, true);
  }
  return new Blob([data], {type: "audio/wav"});
}

export async function recordMono(onLimit) {
  if (!navigator.mediaDevices?.getUserMedia || !globalThis.AudioContext) {
    throw new Error("Cần trình duyệt hỗ trợ mic trên HTTPS hoặc localhost.");
  }
  const audio = new AudioContext();
  let stream;
  const close = async () => {
    stream?.getTracks().forEach((track) => track.stop());
    if (audio.state !== "closed") await audio.close();
  };
  try {
    await audio.resume();
    stream = await navigator.mediaDevices.getUserMedia({audio: {channelCount: 1}});
    await audio.audioWorklet.addModule("/tutor/assets/pcm-worklet.js");
    const node = new AudioWorkletNode(audio, "mono-capture");
    const source = audio.createMediaStreamSource(stream);
    const muted = audio.createGain();
    muted.gain.value = 0;
    source.connect(node).connect(muted).connect(audio.destination);
    // Bộ phân tích chỉ để vẽ sóng âm khi đang thu.
    const analyser = audio.createAnalyser();
    analyser.fftSize = 1024;
    source.connect(analyser);
    const samples = new Float32Array(audio.sampleRate * MAX_SECONDS);
    let written = 0;
    let finish;
    const flushed = new Promise((resolve) => { finish = resolve; });
    node.port.onmessage = ({data}) => {
      if (data === "done") { finish(); return; }
      const part = data.subarray(0, samples.length - written);
      samples.set(part, written);
      written += part.length;
    };
    const timeout = setTimeout(onLimit, MAX_SECONDS * 1000);
    const stop = async () => {
      clearTimeout(timeout);
      node.port.postMessage("stop");
      let fallback;
      try {
        await Promise.race([flushed, new Promise((resolve) => { fallback = setTimeout(resolve, 650); })]);
        return encodeWav(samples.subarray(0, written), audio.sampleRate);
      } finally {
        clearTimeout(fallback);
        await close();
      }
    };
    stop.analyser = analyser;
    // Hủy thu: bỏ âm thanh, không gửi.
    stop.cancel = async () => { clearTimeout(timeout); node.port.postMessage("stop"); await close(); };
    return stop;
  } catch (error) {
    await close();
    throw error;
  }
}
