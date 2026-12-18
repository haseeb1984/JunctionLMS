#!/usr/bin/env ruby
# Validate the repository's Dependabot configuration before CI accepts it.
require "yaml"
require "pathname"

root = Pathname.new(__dir__).parent
config_path = root.join(".github/dependabot.yml")
config = YAML.safe_load(config_path.read, permitted_classes: [], permitted_symbols: [], aliases: false)
errors = []

unless config.is_a?(Hash) && config["version"] == 2 && config["updates"].is_a?(Array)
  abort "Dependabot config must declare version: 2 and an updates array."
end

seen = {}
config["updates"].each_with_index do |entry, index|
  label = "updates[#{index}]"
  unless entry.is_a?(Hash)
    errors << "#{label} must be a mapping"
    next
  end

  ecosystem = entry["package-ecosystem"]
  directory = entry["directory"]
  schedule = entry["schedule"]
  key = [ecosystem, directory]

  errors << "#{label} has an unsupported package ecosystem" unless %w[nuget npm github-actions].include?(ecosystem)
  errors << "#{label} has a missing or duplicate ecosystem/directory pair: #{key.inspect}" if directory.nil? || seen[key]
  seen[key] = true

  unless directory.is_a?(String) && directory.start_with?("/")
    errors << "#{label} directory must be an absolute repository path"
    next
  end

  filesystem_path = root.join(directory.delete_prefix("/"))
  errors << "#{label} directory does not exist: #{directory}" unless filesystem_path.directory?

  case ecosystem
  when "nuget"
    errors << "#{label} has no project file in #{directory}" unless filesystem_path.glob("*.csproj").any?
  when "npm"
    errors << "#{label} has no package.json in #{directory}" unless filesystem_path.join("package.json").file?
  when "github-actions"
    errors << "#{label} must target repository root" unless directory == "/"
    errors << "#{label} has no workflow definitions" unless root.join(".github/workflows").directory? &&
      root.join(".github/workflows").glob("*.yml").any?
  end

  errors << "#{label} must use a weekly schedule" unless schedule.is_a?(Hash) && schedule["interval"] == "weekly"
  if ecosystem != "github-actions"
    errors << "#{label} must group minor and patch updates" unless
      entry.dig("groups")&.values&.any? { |group| group["update-types"] == %w[minor patch] }
    errors << "#{label} must not group major updates" if
      entry.dig("groups")&.values&.any? { |group| Array(group["update-types"]).include?("major") }
  end
end

errors << "No NuGet update entries are configured" unless seen.keys.any? { |ecosystem, _| ecosystem == "nuget" }
errors << "No npm update entry is configured" unless seen.keys.any? { |ecosystem, _| ecosystem == "npm" }
errors << "No GitHub Actions update entry is configured" unless seen.keys.any? { |ecosystem, _| ecosystem == "github-actions" }

if errors.any?
  warn "Dependabot configuration validation failed:"
  errors.each { |error| warn " - #{error}" }
  exit 1
end

puts "Dependabot configuration valid: #{config["updates"].length} update targets checked."
