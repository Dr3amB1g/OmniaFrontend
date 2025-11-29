#!/usr/bin/env python3
"""
Script to update all remaining category sections in PCOrganizerView.xaml
to add expand/collapse functionality with View More buttons
"""

# Read the file
with open(r"C:\Users\thebr\OneDrive\Desktop\OMNIA\OMNIA\Views\PCOrganizerView.xaml", "r", encoding="utf-8") as f:
    content = f.read()

# Define replacements for each category
categories = [
    {
        "name": "Documents",
        "icon": "📄",
        "command": "SelectAllDocumentsCommand",
        "toggle": "ToggleDocumentsCommand",
        "expanded": "IsDocumentsExpanded",
        "count": "DocumentsCount",
        "size": "DocumentsSizeFormatted"
    },
    {
        "name": "Images",
        "icon": "🖼️",
        "command": "SelectAllImagesCommand",
        "toggle": "ToggleImagesCommand",
        "expanded": "IsImagesExpanded",
        "count": "ImagesCount",
        "size": "ImagesSizeFormatted"
    },
    {
        "name": "Shortcuts",
        "icon": "🔗",
        "command": "SelectAllShortcutsCommand",
        "toggle": "ToggleShortcutsCommand",
        "expanded": "IsShortcutsExpanded",
        "count": "ShortcutsCount",
        "size": "ShortcutsSizeFormatted"
    },
    {
        "name": "Executables",
        "icon": "⚙️",
        "display_name": "Applications",
        "command": "SelectAllExecutablesCommand",
        "toggle": "ToggleExecutablesCommand",
        "expanded": "IsExecutablesExpanded",
        "count": "ExecutablesCount",
        "size": "ExecutablesSizeFormatted"
    },
    {
        "name": "OtherItems",
        "icon": "📦",
        "display_name": "Other",
        "command": "SelectAllOtherCommand",
        "toggle": "ToggleOtherItemsCommand",
        "expanded": "IsOtherItemsExpanded",
        "count": "OtherItemsCount",
        "size": "OtherItemsSizeFormatted"
    }
]

for cat in categories:
    display_name = cat.get("display_name", cat["name"])

    # Old pattern to find
    old_pattern = f'''                                        <Grid Margin="0,0,0,8">
                                            <Grid.ColumnDefinitions>
                                                <ColumnDefinition Width="Auto"/>
                                                <ColumnDefinition Width="*"/>
                                                <ColumnDefinition Width="Auto"/>
                                            </Grid.ColumnDefinitions>

                                            <CheckBox Grid.Column="0" Content="{cat['icon']} {display_name}" FontWeight="SemiBold" FontSize="14"
                                                     Command="{{Binding {cat['command']}}}" Margin="0,0,12,0"/>
                                            <TextBlock Grid.Column="2" Style="{{StaticResource SmallText}}" Opacity="0.7">
                                                <Run Text="{{Binding {cat['count']}, Mode=OneWay}}"/> items • <Run Text="{{Binding {cat['size']}, Mode=OneWay}}"/>
                                            </TextBlock>
                                        </Grid>

                                        <ItemsControl ItemsSource="{{Binding {cat['name']}}}">'''

    # New pattern to replace with
    new_pattern = f'''                                        <Grid Margin="0,0,0,8">
                                            <Grid.ColumnDefinitions>
                                                <ColumnDefinition Width="Auto"/>
                                                <ColumnDefinition Width="*"/>
                                                <ColumnDefinition Width="Auto"/>
                                                <ColumnDefinition Width="Auto"/>
                                            </Grid.ColumnDefinitions>

                                            <CheckBox Grid.Column="0" Content="{cat['icon']} {display_name}" FontWeight="SemiBold" FontSize="14"
                                                     Command="{{Binding {cat['command']}}}" Margin="0,0,12,0"
                                                     Visibility="{{Binding {cat['expanded']}, Converter={{StaticResource BoolToVisibilityConverter}}, Mode=OneWay}}"/>
                                            <TextBlock Grid.Column="0" Text="{cat['icon']} {display_name}" FontWeight="SemiBold" FontSize="14" VerticalAlignment="Center" Margin="0,0,12,0"
                                                      Visibility="{{Binding {cat['expanded']}, Converter={{StaticResource InverseBoolToVisibilityConverter}}, Mode=OneWay}}"/>
                                            <TextBlock Grid.Column="2" Style="{{StaticResource SmallText}}" Opacity="0.7" Margin="0,0,8,0">
                                                <Run Text="{{Binding {cat['count']}, Mode=OneWay}}"/> items • <Run Text="{{Binding {cat['size']}, Mode=OneWay}}"/>
                                            </TextBlock>
                                            <Button Grid.Column="3"
                                                    Content="{{Binding {cat['expanded']}, Converter={{StaticResource BoolToExpandTextConverter}}, Mode=OneWay}}"
                                                    Command="{{Binding {cat['toggle']}}}"
                                                    Style="{{StaticResource ModernButton}}"
                                                    Padding="8,4" FontSize="11"/>
                                        </Grid>

                                        <ItemsControl ItemsSource="{{Binding {cat['name']}}}"
                                                     Visibility="{{Binding {cat['expanded']}, Converter={{StaticResource BoolToVisibilityConverter}}, Mode=OneWay}}">'''

    content = content.replace(old_pattern, new_pattern)

# Write the updated content back
with open(r"C:\Users\thebr\OneDrive\Desktop\OMNIA\OMNIA\Views\PCOrganizerView.xaml", "w", encoding="utf-8") as f:
    f.write(content)

print("Successfully updated all category sections!")
