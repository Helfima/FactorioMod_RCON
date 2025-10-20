---
-- Description of the module.
-- @class Command
--
local Command = {
  -- single-line comment
  classname = "HMCommand"
}

-------------------------------------------------------------------------------
-- Start
--
function Command.start()
    commands.add_command("get_recipes","helmod commands", Command.get_recipes)
    commands.add_command("get_recipe","helmod commands", Command.get_recipe)
end


function Command.get_recipes(event)
    local recipes = prototypes.recipe
    local response = {}
    for key, recipe in pairs(recipes) do
        local result = Command.convert_recipe(recipe)
        table.insert(response, result)
    end
    local json = helpers.table_to_json(response)
    rcon.print( json )
end

function Command.get_recipe(event)
    local name = event.parameter
    if name ~= nil then
    local recipe = prototypes.recipe[name]
    if recipe ~= nil then
        local response = Command.convert_recipe(recipe)
        local json = helpers.table_to_json(response)
        rcon.print( json )
    else
        rcon.print( "Recipe not found" )
    end
    else
        rcon.print( "Recipe name null" )
    end
end

function Command.convert_recipe(recipe)
    local response = {}
    response.name = recipe.name
    response.enabled = recipe.enabled
    response.energy = recipe.energy
    response.ingredients = recipe.ingredients
    response.products = recipe.products
    return response
end
return Command
