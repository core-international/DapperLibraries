namespace DapperLibrary.Docker;

/// <summary>
/// The install scripts, for <c>/bin/sh</c>. The work is in a function called with an empty standard input: the shell
/// reads the script itself from there, and a command that read it too would swallow the rest of the script.
/// </summary>
internal static class DockerInstallScripts
{
    private const string Prologue = @"
set -e
as_root() {
  if [ ""$(id -u)"" -eq 0 ]; then ""$@""; else sudo ""$@""; fi
}
tmp=$(mktemp -d)
";

    /// <summary>Runs Docker's convenience script, which supports the main distributions.</summary>
    public const string Linux = Prologue + @"
trap 'rm -rf ""$tmp""' EXIT
main() {
  if command -v curl >/dev/null 2>&1; then
    curl -fsSL https://get.docker.com -o ""$tmp/get-docker.sh""
  else
    wget -qO ""$tmp/get-docker.sh"" https://get.docker.com
  fi
  as_root sh ""$tmp/get-docker.sh""
  if [ ""$(id -u)"" -ne 0 ]; then
    echo ""To use Docker without sudo, run 'sudo usermod -aG docker $(id -un)' and log in again.""
  fi
}
main </dev/null
";

    /// <summary>
    /// The documented command-line install of Docker Desktop. <c>--user</c> also links the command-line tools and the
    /// default socket. The license is not accepted here: Docker Desktop asks for it when it starts.
    /// </summary>
    public const string MacOs = Prologue + @"
mounted=
cleanup() {
  if [ -n ""$mounted"" ]; then as_root hdiutil detach /Volumes/Docker || true; fi
  rm -rf ""$tmp""
}
trap cleanup EXIT
main() {
  arch=amd64
  if [ ""$(sysctl -n hw.optional.arm64 2>/dev/null)"" = 1 ]; then arch=arm64; fi
  curl -fsSL ""https://desktop.docker.com/mac/main/$arch/Docker.dmg"" -o ""$tmp/Docker.dmg""
  as_root hdiutil attach -nobrowse ""$tmp/Docker.dmg""
  mounted=1
  as_root /Volumes/Docker/Docker.app/Contents/MacOS/install --user=""${SUDO_USER:-$(id -un)}""
  open -a Docker || echo 'Start Docker Desktop to accept its license.'
}
main </dev/null
";
}
