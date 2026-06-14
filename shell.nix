{ pkgs ? import <nixpkgs> {} }:
pkgs.mkShell {
  nativeBuildInputs = [
    pkgs.dotnet-sdk_10
  ];

  buildInputs = [
    pkgs.raylib
    pkgs.libdecor

    # OpenGL / Vulkan
    pkgs.libGL
    pkgs.vulkan-loader
    pkgs.vulkan-headers

    # X11
    pkgs.libx11
    pkgs.libxcursor
    pkgs.libxi
    pkgs.libxinerama
    pkgs.libxrandr

    # Wayland
    pkgs.wayland
    pkgs.wayland-protocols
    pkgs.libxkbcommon

    # Audio
    pkgs.alsa-lib
    pkgs.pulseaudio
  ];

  shellHook = ''
    echo "dot8 dev shell ready"
    export LD_LIBRARY_PATH="${pkgs.raylib}/lib:${pkgs.libGL}/lib:${pkgs.vulkan-loader}/lib:${pkgs.wayland}/lib:${pkgs.libxkbcommon}/lib:$LD_LIBRARY_PATH"
  '';
}