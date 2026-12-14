import XCTest

// Run on a new dedicated simulator. Open the game only once Safari is ready.
final class GizmoWebTests: XCTestCase {
    @MainActor func testSafariPlayer() throws {
        let safari = XCUIApplication(bundleIdentifier: "com.apple.mobilesafari")
        let device = XCUIDevice.shared
        device.orientation = .portrait
        defer { device.orientation = .portrait }
        safari.activate()
        XCTAssertTrue(safari.wait(for: .runningForeground, timeout: 20))
        let url = try XCTUnwrap(ProcessInfo.processInfo.environment["GIZMO_PLAY_URL"])
        safari.open(try XCTUnwrap(URL(string: url)))
        func hit(_ x: CGFloat, _ y: CGFloat) -> XCUICoordinate {
            safari.coordinate(withNormalizedOffset: CGVector(dx: x, dy: y))
        }
        func photo(_ name: String) {
            let a = XCTAttachment(screenshot: XCUIScreen.main.screenshot())
            a.name = name
            a.lifetime = .keepAlways
            add(a)
        }
        // The link becomes accessible once Unity is ready at the title.
        let home = safari.webViews.links["Game website"].firstMatch
        guard home.waitForExistence(timeout: 90) else {
            photo("WebLaunchFailed")
            return XCTFail("The game did not reach its title in Safari")
        }
        Thread.sleep(forTimeInterval: 0.5)
        photo("WebTitle")
        hit(0.5,0.636).tap()
        XCTAssertTrue(home.waitForNonExistence(timeout: 5))
        hit(0.19,0.68).press(forDuration: 0.16, thenDragTo: hit(0.55,0.58))
        hit(0.877,0.833).tap()
        photo("WebPlay")
        hit(0.934,0.098).tap()
        photo("WebPause")
        device.orientation = .landscapeLeft
        Thread.sleep(forTimeInterval: 0.8)
        photo("WebLandscape")
        device.orientation = .portrait
        Thread.sleep(forTimeInterval: 0.8)
        hit(0.292,0.632).tap() // Save & exit from the pause screen.
        XCTAssertTrue(home.waitForExistence(timeout: 5))
        photo("WebSaved")
        XCTAssertEqual(safari.state, .runningForeground)
    }
}
