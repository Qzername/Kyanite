{
  description = "Kyanite";

  inputs = {
    nixpkgs.url = "github:nixos/nixpkgs?ref=nixpkgs-unstable";
  };

  outputs =
    { nixpkgs, ... }:
    let
      pkgs = nixpkgs.legacyPackages.x86_64-linux;
    in
    {
      devShells.x86_64-linux.default = pkgs.mkShell {
        inputsFrom = [ (pkgs.callPackage ./nix/package.nix { }) ];
        packages = with pkgs; [
          nuget-to-json
          libnotify

          (writeShellScriptBin "format" ''
            cd "$(git rev-parse --show-toplevel)"
            dotnet format Kyanite.slnx --no-restore
            dotnet xstyler -d . -r
            cd -
          '')

          (writeShellScriptBin "update-deps" ''
            dotnet restore App/Kyanite.Desktop/Kyanite.Desktop.csproj --packages out
            nuget-to-json out > nix/deps.json
            rm -rf out
          '')
        ];

        DOTNET_ROOT = "${pkgs.dotnet-sdk_10}/share/dotnet";
        LD_LIBRARY_PATH = pkgs.lib.makeLibraryPath (
          with pkgs;
          [
            # common
            fontconfig

            # x11
            libx11
            libice
            libsm
            libxcursor
            libxrandr
            libxi
            libxext
            libxfixes

            # wayland
            wayland
            libxkbcommon
            libgbm
            libdrm

            # gpu acceleration
            libglvnd
            mesa
          ]
        );
      };

      packages.x86_64-linux.default = pkgs.callPackage ./nix/package.nix { };

      overlays.default = final: prev: {
        kyanite = final.callPackage ./nix/package.nix { };
      };
    };
}
