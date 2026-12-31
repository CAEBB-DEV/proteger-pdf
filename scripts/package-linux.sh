#!/usr/bin/env bash
set -euo pipefail

# Empaqueta ProtegerPdf para Linux en formato .deb y .AppImage
# Uso:
#   ./scripts/package-linux.sh <version> <publish_dir> <output_dir> [--skip-appimage]
# Ejemplo:
#   ./scripts/package-linux.sh 1.0.0 publish/linux-x64 dist

if [[ $# -lt 3 || $# -gt 4 ]]; then
    echo "Uso: $0 <version> <publish_dir> <output_dir> [--skip-appimage]" >&2
    exit 1
fi

VERSION="$1"
PUBLISH_DIR="$2"
OUTPUT_DIR="$3"
SKIP_APPIMAGE="false"

if [[ "${4:-}" == "--skip-appimage" ]]; then
    SKIP_APPIMAGE="true"
elif [[ -n "${4:-}" ]]; then
    echo "Opción desconocida: $4" >&2
    exit 1
fi

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO_ROOT="$(cd "${SCRIPT_DIR}/.." && pwd)"

if [[ ! -d "${PUBLISH_DIR}" ]]; then
    echo "Error: no existe el directorio de publicación: ${PUBLISH_DIR}" >&2
    exit 1
fi

mkdir -p "${OUTPUT_DIR}"
WORK_DIR="$(mktemp -d)"

cleanup() {
    rm -rf "${WORK_DIR}"
}
trap cleanup EXIT

# Normalizar versión para Debian (sin prefijo 'v')
DEB_VERSION="${VERSION#v}"
DEB_NAME="ProtegerPdf-${DEB_VERSION}-linux-x64.deb"
DEB_PATH="${OUTPUT_DIR}/${DEB_NAME}"
DEB_ROOT="${WORK_DIR}/deb-pkg"

echo "Construyendo paquete Debian ${DEB_PATH}..."
mkdir -p \
    "${DEB_ROOT}/DEBIAN" \
    "${DEB_ROOT}/opt/proteger-pdf" \
    "${DEB_ROOT}/usr/bin" \
    "${DEB_ROOT}/usr/share/applications" \
    "${DEB_ROOT}/usr/share/icons/hicolor/256x256/apps"

cp -R "${PUBLISH_DIR}/." "${DEB_ROOT}/opt/proteger-pdf/"
chmod +x "${DEB_ROOT}/opt/proteger-pdf/ProtegerPdf.Desktop"
ln -s /opt/proteger-pdf/ProtegerPdf.Desktop "${DEB_ROOT}/usr/bin/proteger-pdf"

cp "${REPO_ROOT}/assets/packaging/linux/proteger-pdf.desktop" \
    "${DEB_ROOT}/usr/share/applications/proteger-pdf.desktop"
cp "${REPO_ROOT}/assets/icons/proteger-pdf.png" \
    "${DEB_ROOT}/usr/share/icons/hicolor/256x256/apps/proteger-pdf.png"

INSTALLED_SIZE="$(du -sk "${DEB_ROOT}/opt" | awk '{print $1}')"

cat > "${DEB_ROOT}/DEBIAN/control" <<EOF
Package: proteger-pdf
Version: ${DEB_VERSION}
Section: utils
Priority: optional
Architecture: amd64
Installed-Size: ${INSTALLED_SIZE}
Depends: libc6, libfontconfig1, libx11-6, libice6, libsm6
Maintainer: ProtegerPdf Contributors <https://github.com/CAEBB-DEV/proteger-pdf>
Homepage: https://github.com/CAEBB-DEV/proteger-pdf
Description: Proteger documentos PDF con contraseña y permisos
 Aplicación de escritorio multiplataforma construida con Avalonia y .NET 10
 bajo licencia MIT. Permite bloquear la apertura, modificación, impresión
 (baja o alta calidad) y copia de contenido en archivos PDF.
EOF

rm -f "${DEB_PATH}"
dpkg-deb --build --root-owner-group "${DEB_ROOT}" "${DEB_PATH}"
echo "Listo: ${DEB_PATH}"

if [[ "${SKIP_APPIMAGE}" == "true" ]]; then
    echo "Se omitió la generación de AppImage (--skip-appimage)."
    exit 0
fi

APPIMAGE_NAME="ProtegerPdf-${DEB_VERSION}-linux-x64.AppImage"
APPIMAGE_PATH="${OUTPUT_DIR}/${APPIMAGE_NAME}"
APPDIR="${WORK_DIR}/ProtegerPdf.AppDir"

echo "Construyendo ${APPIMAGE_PATH}..."
mkdir -p "${APPDIR}/usr/bin"
cp -R "${PUBLISH_DIR}/." "${APPDIR}/usr/bin/"
chmod +x "${APPDIR}/usr/bin/ProtegerPdf.Desktop"

cat > "${APPDIR}/AppRun" <<'EOF'
#!/usr/bin/env bash
HERE="$(dirname "$(readlink -f "$0")")"
exec "${HERE}/usr/bin/ProtegerPdf.Desktop" "$@"
EOF
chmod +x "${APPDIR}/AppRun"

cp "${REPO_ROOT}/assets/packaging/linux/proteger-pdf.desktop" "${APPDIR}/proteger-pdf.desktop"
cp "${REPO_ROOT}/assets/icons/proteger-pdf.png" "${APPDIR}/proteger-pdf.png"
ln -sf proteger-pdf.png "${APPDIR}/.DirIcon"

if command -v appimagetool >/dev/null 2>&1; then
    APPIMAGETOOL="appimagetool"
else
    APPIMAGETOOL="${WORK_DIR}/appimagetool-x86_64.AppImage"
    curl -fsSL \
        "https://github.com/AppImage/appimagetool/releases/download/continuous/appimagetool-x86_64.AppImage" \
        -o "${APPIMAGETOOL}"
    chmod +x "${APPIMAGETOOL}"
fi

rm -f "${APPIMAGE_PATH}"
ARCH=x86_64 APPIMAGE_EXTRACT_AND_RUN=1 "${APPIMAGETOOL}" "${APPDIR}" "${APPIMAGE_PATH}"
echo "Listo: ${APPIMAGE_PATH}"
