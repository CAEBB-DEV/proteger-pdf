#!/usr/bin/env bash
set -euo pipefail

# Empaqueta ProtegerPdf para macOS en un bundle .app y una imagen .dmg
# Uso:
#   ./scripts/package-macos.sh <version> <rid> <publish_dir> <output_dir>
# Ejemplo:
#   ./scripts/package-macos.sh 1.0.0 osx-arm64 publish/osx-arm64 dist

if [[ $# -ne 4 ]]; then
    echo "Uso: $0 <version> <rid> <publish_dir> <output_dir>" >&2
    exit 1
fi

VERSION="$1"
RID="$2"
PUBLISH_DIR="$3"
OUTPUT_DIR="$4"

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO_ROOT="$(cd "${SCRIPT_DIR}/.." && pwd)"

case "${RID}" in
    osx-arm64) ARCH_LABEL="arm64" ;;
    osx-x64)   ARCH_LABEL="x64" ;;
    *)         ARCH_LABEL="${RID#osx-}" ;;
esac

APP_NAME="Proteger Pdf"
APP_BUNDLE="${OUTPUT_DIR}/${APP_NAME}.app"
DMG_NAME="ProtegerPdf-${VERSION}-macos-${ARCH_LABEL}.dmg"
DMG_PATH="${OUTPUT_DIR}/${DMG_NAME}"
STAGE_DIR="$(mktemp -d)"

cleanup() {
    rm -rf "${STAGE_DIR}"
}
trap cleanup EXIT

if [[ ! -d "${PUBLISH_DIR}" ]]; then
    echo "Error: no existe el directorio de publicación: ${PUBLISH_DIR}" >&2
    exit 1
fi

mkdir -p "${OUTPUT_DIR}"
rm -rf "${APP_BUNDLE}" "${DMG_PATH}"

echo "Creando bundle ${APP_BUNDLE} (${RID})..."
mkdir -p "${APP_BUNDLE}/Contents/MacOS" "${APP_BUNDLE}/Contents/Resources"

cp -R "${PUBLISH_DIR}/." "${APP_BUNDLE}/Contents/MacOS/"
chmod +x "${APP_BUNDLE}/Contents/MacOS/ProtegerPdf.Desktop"

cp "${REPO_ROOT}/assets/icons/proteger-pdf.icns" "${APP_BUNDLE}/Contents/Resources/proteger-pdf.icns"
cp "${REPO_ROOT}/assets/packaging/macos/Info.plist" "${APP_BUNDLE}/Contents/Info.plist"

if [[ -x /usr/libexec/PlistBuddy ]]; then
    /usr/libexec/PlistBuddy -c "Set :CFBundleShortVersionString ${VERSION}" "${APP_BUNDLE}/Contents/Info.plist"
    /usr/libexec/PlistBuddy -c "Set :CFBundleVersion ${VERSION}" "${APP_BUNDLE}/Contents/Info.plist"
else
    sed -i.bak \
        -e "/CFBundleShortVersionString/{n;s|<string>.*</string>|<string>${VERSION}</string>|;}" \
        -e "/CFBundleVersion/{n;s|<string>.*</string>|<string>${VERSION}</string>|;}" \
        "${APP_BUNDLE}/Contents/Info.plist"
    rm -f "${APP_BUNDLE}/Contents/Info.plist.bak"
fi

if command -v codesign >/dev/null 2>&1; then
    echo "Aplicando firma ad-hoc a ${APP_BUNDLE}..."
    codesign --force --deep --sign - "${APP_BUNDLE}"
else
    echo "Aviso: codesign no está disponible; se omite la firma ad-hoc."
fi

echo "Generando imagen ${DMG_PATH}..."
cp -R "${APP_BUNDLE}" "${STAGE_DIR}/${APP_NAME}.app"
ln -s /Applications "${STAGE_DIR}/Applications"

hdiutil create \
    -volname "${APP_NAME} ${VERSION}" \
    -srcfolder "${STAGE_DIR}" \
    -ov \
    -format UDZO \
    "${DMG_PATH}"

echo "Listo: ${DMG_PATH}"
