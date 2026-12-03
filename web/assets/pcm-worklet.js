class MonoCapture extends AudioWorkletProcessor {
  constructor() {
    super();
    this.buffer = new Float32Array(2048);
    this.offset = 0;
    this.recording = true;
    this.port.onmessage = () => {
      this.recording = false;
      if (this.offset) this.port.postMessage(this.buffer.slice(0, this.offset));
      this.port.postMessage("done");
    };
  }

  process(inputs) {
    if (!this.recording) return false;
    const channels = inputs[0];
    if (!channels?.length) return true;
    for (let i = 0; i < channels[0].length; i++) {
      let sum = 0;
      for (const channel of channels) sum += channel[i];
      this.buffer[this.offset++] = sum / channels.length;
      if (this.offset === this.buffer.length) {
        this.port.postMessage(this.buffer);
        this.offset = 0;
      }
    }
    return true;
  }
}

registerProcessor("mono-capture", MonoCapture);
