import XCTest

final class GizmoTests: XCTestCase {
    @MainActor func testPortraitAndLandscape() throws {
        let app = XCUIApplication(bundleIdentifier: "com.nearbycoder.gizmosnightshift")
        let device = XCUIDevice.shared
        device.orientation = .portrait
        defer { device.orientation = .portrait }
        app.launch()
        XCTAssertTrue(app.wait(for: .runningForeground, timeout: 25))
        func at(_ x: CGFloat, _ y: CGFloat) -> XCUICoordinate {
            app.coordinate(withNormalizedOffset: CGVector(dx:x, dy:y))
        }
        func capture(_ name: String) {
            let attachment = XCTAttachment(screenshot: XCUIScreen.main.screenshot())
            attachment.name = name
            attachment.lifetime = .keepAlways
            add(attachment)
        }
        Thread.sleep(forTimeInterval: 1.2)
        capture("Title")
        at(0.5,0.687).tap()
        at(0.16,0.7).press(forDuration: 0.22, thenDragTo: at(0.58,0.57))
        at(0.87,0.902).tap()
        capture("Playing")
        at(0.934,0.1).tap()
        capture("Pause")
        device.orientation = .landscapeLeft
        capture("Landscape")
        XCTAssertEqual(app.state, .runningForeground)
        app.terminate()
        app.launch()
        XCTAssertTrue(app.wait(for: .runningForeground, timeout: 25))
        Thread.sleep(forTimeInterval: 0.8)
        capture("Return")
    }
}
