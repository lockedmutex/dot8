{ pkgs ? import <nixpkgs> {} }:
pkgs.mkShell {
  nativeBuildInputs = [
    pkgs.dotnet-sdk_10
  ];

  buildInputs = [
    pkgs.raylib

    # OpenGL / Vulkan
    pkgs.libGL
    pkgs.vulkan-loader
    pkgs.vulkan-headers

    # X11
    pkgs.xorg.libX11
    pkgs.xorg.libXcursor
    pkgs.xorg.libXi
    pkgs.xorg.libXinerama
    pkgs.xorg.libXrandr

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