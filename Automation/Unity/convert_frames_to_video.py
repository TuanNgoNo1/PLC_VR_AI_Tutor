#!/usr/bin/env python3
# Script convert các frame PNG thành video
# Cách dùng: python convert_frames_to_video.py [output_video.mp4]
# Nếu không có tham số, output là VRRecordings/video_demo.mp4

import os
import sys
import cv2
import glob
from pathlib import Path

def main():
    # Đấu nối đường dẫn thư mục VRRecordings
    script_dir = Path(__file__).parent.resolve()
    project_root = script_dir.parent.parent
    record_folder = project_root / 'VRRecordings'

    output_path = record_folder / 'video_demo.mp4'

    if len(sys.argv) > 1:
        output_path = Path(sys.argv[1])
        if not output_path.suffix:
            output_path = output_path.with_suffix('.mp4')

    # Tìm tất cả frame PNG
    frame_files = sorted(glob.glob(str(record_folder / 'frame_*.png')))

    if not frame_files:
        print(f'Không tìm thấy frame nào trong {record_folder}')
        return

    print(f'Tìm thấy {len(frame_files)} frame')

    # Đọc frame đầu tiên để lấy kích thước
    first_frame = cv2.imread(frame_files[0])
    height, width, layers = first_frame.shape
    size = (width, height)

    print(f'Kích thước video: {size[0]}x{size[1]}')

    # Tạo video writer (FPS 30)
    fourcc = cv2.VideoWriter_fourcc(*'mp4v')
    out = cv2.VideoWriter(str(output_path), fourcc, 30.0, size)

    for i, frame_path in enumerate(frame_files):
        frame = cv2.imread(frame_path)
        if frame is not None:
            out.write(frame)
        if (i + 1) % 100 == 0:
            print(f'Đã xử lý {i + 1}/{len(frame_files)} frame')

    out.release()
    print(f'Đã tạo video thành công: {output_path}')
    print(f'Tổng thời gian video: {len(frame_files) / 30:.2f} giây')

if __name__ == '__main__':
    try:
        main()
    except ImportError:
        print('Cần cài OpenCV: pip install opencv-python')
    except Exception as e:
        print(f'Lỗi: {e}')
