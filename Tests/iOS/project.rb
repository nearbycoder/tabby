# Build a standalone XCUITest runner for the app already on the test simulator.
require "xcodeproj"
require "fileutils"
base = File.expand_path("../../Builds/iOS-uitest", __dir__)
FileUtils.mkdir_p(base)
project = Xcodeproj::Project.new(File.join(base, "TestNight.xcodeproj"))
test = project.new_target(:ui_test_bundle, "NightScreens", :ios, "16.4", nil, :swift)
source = ENV["GIZMO_WEB_QA"].to_s.empty? ? "GizmoTests.swift" : "GizmoWebTests.swift"
test.add_file_references([project.main_group.new_file(File.join(__dir__, source))])
test.build_configurations.each do |cfg|
  cfg.build_settings["GENERATE_INFOPLIST_FILE"] = "YES"
  cfg.build_settings["PRODUCT_BUNDLE_IDENTIFIER"] = "com.nearbycoder.NightScreens"
  cfg.build_settings["SWIFT_VERSION"] = "5.0"
  cfg.build_settings["CODE_SIGN_STYLE"] = "Automatic"
  cfg.build_settings["TARGETED_DEVICE_FAMILY"] = "1,2"
end
project.save
scheme = Xcodeproj::XCScheme.new
scheme.add_build_target(test)
scheme.add_test_target(test)
unless ENV["GIZMO_WEB_QA"].to_s.empty?
  site = ENV.fetch("SITE_URL", "https://nearbycoder.github.io/tabby/")
  scheme.test_action.should_use_launch_scheme_args_env = false
  scheme.test_action.environment_variables = Xcodeproj::XCScheme::EnvironmentVariables.new(
    [{ key: "GIZMO_PLAY_URL", value: site + "play/" }]
  )
end
scheme.save_as(project.path, "NightScreens", true)
